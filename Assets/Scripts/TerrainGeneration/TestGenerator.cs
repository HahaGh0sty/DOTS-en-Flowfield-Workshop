using JUtils;
using Managers;
using UnityEngine;

namespace TerrainGeneration {
    public class TestGenerator : MonoBehaviour {
        [SerializeField] private Generator generator;
        [SerializeField, SerializeInterface(typeof(IGeneratorApi))] private Object gen;
        private IGeneratorApi generatorApi => (IGeneratorApi)gen;


        [Button(clickableInEditor = true)]
        public void Generate() {
            SeedProvider.RegenerateSeed();
            generator.BenchmarkGenerate(generatorApi);
        }
    }
}