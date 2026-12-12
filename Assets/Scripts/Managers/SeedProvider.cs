using UnityEngine;



namespace Managers
{
    public static class SeedProvider
    {
        public static void RegenerateSeed()
        {
            seed = Random.Range(-100000, 100000);
        }
        
        public static int seed;


        static SeedProvider()
        {
            RegenerateSeed();
        }
    }
}
