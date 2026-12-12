using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Rendering;
using Random = System.Random;



namespace TerrainGeneration
{
    public static class MeshGenerator
    {
        /// <summary>
        /// Generates a mesh from a heightmap.
        /// </summary>
        public static Mesh GenerateMesh(float[,] map, float minHeight)
        {
            List<Vector3> vertices  = new();
            List<int> triangles     = new();
            List<Vector2> uvs       = new();

            int width  = map.GetLength(1);
            int height = map.GetLength(0);
            
            float iWidth  = 1f / width;
            float iHeight  = 1f / height;

            int verticesCount = 0;
            const float y = 0.5f;
            
            //  Quality of life
            
            bool Contains(int x, int z)
            {
                return x >= 0 && z >= 0 && x < width && z < height;
            }
            
            Vector2 GetUV(int x, int z)
            {
                return new Vector2(x * iWidth, z * iHeight);
            }
            
            //  Adds the vertices so that the mesh doesn't look flat.

            void CheckPosition(int originX, int originZ, int x, int z)
            {
                if (Contains(x, z) && map[z,x] > minHeight) return;

                Vector3 origin = new Vector3(originX+.5f, 0, originZ+.5f);
                Vector3 center = new Vector3(x+.5f, 0, z+.5f);
                Quaternion angle = Quaternion.LookRotation(center - origin);
                
                Vector3 a = angle * new Vector3(.5f,  .5f, -y);
                Vector3 b = angle * new Vector3(-.5f, .5f, -y);
                Vector3 c = angle * new Vector3(.5f,  -.5f,-y);
                Vector3 d = angle * new Vector3(-.5f, -.5f,-y);
                    
                uvs.Add(GetUV(originX,     originZ));
                uvs.Add(GetUV(originX+1, originZ));
                uvs.Add(GetUV(originX,     originZ+1));
                uvs.Add(GetUV(originX+1, originZ+1));
                
                vertices.Add(center + a);
                vertices.Add(center + b);
                vertices.Add(center + c);
                vertices.Add(center + d);
                
                triangles.Add(verticesCount+0);
                triangles.Add(verticesCount+1);
                triangles.Add(verticesCount+2);
                triangles.Add(verticesCount+2);
                triangles.Add(verticesCount+1);
                triangles.Add(verticesCount+3);
                
                verticesCount += 4;
            }
            
            //  Loops thru all the points
                
            for (int z = 0; z < height; z++) {
                for (int x = 0; x < width; x++) {
                    if (map[z, x] < minHeight) continue;
                    
                    vertices.Add(new Vector3(x,     y, z));
                    vertices.Add(new Vector3(x+1, y, z));
                    vertices.Add(new Vector3(x,     y, z+1));
                    vertices.Add(new Vector3(x+1, y, z+1));
                    
                    uvs.Add(GetUV(x,     z));
                    uvs.Add(GetUV(x+1, z));
                    uvs.Add(GetUV(x,     z+1));
                    uvs.Add(GetUV(x+1, z+1));
                    
                    triangles.Add(verticesCount+2);
                    triangles.Add(verticesCount+1);
                    triangles.Add(verticesCount+0);
                    
                    triangles.Add(verticesCount+3);
                    triangles.Add(verticesCount+1);
                    triangles.Add(verticesCount+2);

                    verticesCount += 4;
                    
                    CheckPosition(x,z,x+1,z);
                    CheckPosition(x,z,x-1,z);
                    CheckPosition(x,z,x,z+1);
                    CheckPosition(x,z,x,z-1);
                }
            }
            
            Mesh mesh = new Mesh {
                indexFormat = IndexFormat.UInt32,
                vertices  = vertices.ToArray(),
                triangles = triangles.ToArray(),
                uv        = uvs.ToArray()
            };
            
            mesh.RecalculateNormals();
            
            return mesh;
        }


        /// <summary>
        /// Generates the texture for the mesh
        /// </summary>
        /// <param name="map">The map with terrain types</param>
        /// <param name="grassColor">The color of the grass</param>
        /// <param name="beachColor">The color of the beach</param>
        /// <param name="seed">Randomizer seed</param>
        /// <param name="randomOffset">Slight randomization on the colors</param>
        /// <returns></returns>
        public static Texture GenerateTexture(TerrainType[,] map, Color grassColor, Color beachColor, int seed, float randomOffset)
        {
            Random randomizer = new Random(seed);
            
            int width  = map.GetLength(1);
            int height = map.GetLength(0);
            
            Texture2D texture = new Texture2D(width, height);
            Color[] colors = new Color[width * height];
            
            for (int z = 0; z < height; z++) {
                for (int x = 0; x < width; x++) {
                    Color color = map[z, x] == TerrainType.Beach ? beachColor : grassColor;
                    
                    float value = (float)randomizer.NextDouble() * randomOffset;
                    Color rand = new Color(value, value, value);
                    
                    colors[z * width + x] = color + rand;
                }
            }
            
            texture.filterMode = FilterMode.Point;
            texture.SetPixels(colors);
            texture.Apply();
            return texture;
        }
    }
}
