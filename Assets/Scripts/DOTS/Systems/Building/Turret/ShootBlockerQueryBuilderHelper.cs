using System;
using DOTS.Components.Building.Turrets;
using Unity.Collections;
using Unity.Entities;
using Unity.Rendering;

namespace DOTS.Systems.Building.Turret {

    [AttributeUsage(AttributeTargets.Struct)]
    public class ShootBlockerAttribute : Attribute {
    }
    
    public static class ShootBlockerQueryBuilderHelper {
        public static EntityQueryBuilder WithShootBlockers(this EntityQueryBuilder entityQueryBuilder) {
            NativeList<ComponentType> enableMissing = new(Allocator.Temp);
            
            foreach (TypeManager.TypeInfo typeInfo in TypeManager.AllTypes) {
                if (!typeInfo.TypeIndex.IsComponentType) { continue; }
                if (typeInfo.Type == null) { continue; }

                object[] attributes = typeInfo.Type.GetCustomAttributes(typeof(ShootBlockerAttribute), false);
                if (attributes.Length == 0) { continue; }

                enableMissing.Add(ComponentType.ReadOnly(typeInfo.TypeIndex));
            }

            entityQueryBuilder.WithNone(ref enableMissing);

            enableMissing.Dispose();

            return entityQueryBuilder;
        }
    }
}