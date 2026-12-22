using StackExchange.Redis;

namespace Ecomesh.Middleware;

public interface IRateLimiter
{
  Task<bool> Canopen(string telemid, int capacity, double refillRatePerSecond);
}

//will be sealed later
public sealed class RateLimiter(IConnectionMultiplexer redis) : IRateLimiter
{ 
  private readonly IDatabase _db = redis.GetDatabase();
  private readonly string LuaScript= """
                                      local key =KEYS[1]  
                                      local maxtokens = tonumber(ARGV[1])
                                      local regenrate = tonumber(ARGV[2])
                                      local now = tonumber(ARGV[3])
                                      local requested = tonumber(ARGV[4])
                                      -- 1. Load existing state
                                      local bucket = redis.call('HMGET', key, 'tokens', 'last_refill')
                                      local currenttokens = tonumber(bucket[1])
                                      local last_refill = tonumber(bucket[2])
                                      
                                      -- 2.This is a Bucket. (with Lazy refill math) (formerly Bucket.refill)
                                      if not currenttokens or not last_refill then
                                          currenttokens = maxtokens
                                          last_refill = now
                                      else
                                          local timediff = math.max(0, now - last_refill)
                                          currenttokens = math.min(maxtokens, currenttokens + (timediff * regenrate))
                                          last_refill = now
                                      end
                                      
                                      -- 3. Theres more. Consume token if available (formerly Bucket.canacceptrequest)
                                      local allowed = 0
                                      if currenttokens >= requested then
                                          currenttokens = currenttokens - requested
                                          allowed = 1
                                      end
                                      -- 4. Persist state and auto-expire when bucket would be full again
                                      redis.call('HSET', key, 'tokens', currenttokens, 'last_refill', last_refill)
                                      local ttl_ms = math.ceil((maxtokens / regenrate) * 1000) + 1000
                                      redis.call('PEXPIRE', key, ttl_ms)
                                      
                                      return allowed
                                      """;
  //much better
  public async Task<bool> Canopen(string telemid,int capacity, double refillRatePerSecond)
  {
      var key = new RedisKey($"ratelimit:{telemid}");
      double now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;

      var result = (int)await _db.ScriptEvaluateAsync(
          LuaScript,
          keys: [key],
          values: [capacity, refillRatePerSecond, now, 1.0]
      );

      return result == 1;
  }
  
}