using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    [FormerlySerializedAs("JobMultiplier.Systems.FactorPersistenceSystem, JobMultiplier")]
    public partial class FactorPersistenceSystem : GameSystemBase, IDefaultSerializable
    {
        public const int kVersion = 1;

        public void SetDefaults(Context context)
        {
            Replace(FactorSnapshot.Neutral());
        }

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            FactorSnapshot snapshot = FactorSnapshot.Of(Mod.Factors);
            writer.Write(kVersion);
            writer.Write(snapshot.ServicesCategory);
            writer.Write(snapshot.Items.Count);
            foreach (ItemFactor item in snapshot.Items)
            {
                writer.Write(item.Key);
                writer.Write(item.Factor);
            }
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int version);
            if (version > kVersion)
            {
                Mod.Log.Warn($"Saved factors use version {version}, newer than {kVersion}: all factors reset to 100 %");
                Replace(FactorSnapshot.Neutral());
                return;
            }
            reader.Read(out int servicesCategory);
            reader.Read(out int count);
            var items = new List<ItemFactor>();
            for (int i = 0; i < count; i++)
            {
                reader.Read(out string key);
                reader.Read(out int factor);
                items.Add(new ItemFactor(key, factor));
            }
            Replace(new FactorSnapshot(servicesCategory, items));
        }

        protected override void OnUpdate()
        {
        }

        void Replace(FactorSnapshot snapshot)
        {
            Mod.Factors.Reset();
            Mod.Factors.CopyServicesFrom(snapshot.ToTable());
            World.GetOrCreateSystemManaged<ServiceMultiplierSystem>().Request();
        }
    }
}
