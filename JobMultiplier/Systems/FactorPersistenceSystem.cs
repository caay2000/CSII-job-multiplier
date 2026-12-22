using System;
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
        public const int kVersion = 2;
        const int kLegacyServicesVersion = 1;

        public void SetDefaults(Context context)
        {
            Replace(FactorSnapshot.Neutral());
        }

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            FactorSnapshot snapshot = FactorSnapshot.Of(Mod.Factors);
            writer.Write(kVersion);
            Category[] categories = (Category[])Enum.GetValues(typeof(Category));
            writer.Write(categories.Length);
            foreach (Category category in categories)
            {
                writer.Write(snapshot.CategoryFactor(category));
            }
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
            if (version == kLegacyServicesVersion)
            {
                Replace(ReadLegacyServices(reader));
                return;
            }
            reader.Read(out int categoryCount);
            var categories = new Dictionary<Category, int>();
            Category[] values = (Category[])Enum.GetValues(typeof(Category));
            for (int i = 0; i < categoryCount; i++)
            {
                reader.Read(out int factor);
                if (i < values.Length)
                {
                    categories[values[i]] = factor;
                }
            }
            reader.Read(out int count);
            var items = new List<ItemFactor>();
            for (int i = 0; i < count; i++)
            {
                reader.Read(out string key);
                reader.Read(out int factor);
                items.Add(new ItemFactor(key, factor));
            }
            Replace(new FactorSnapshot(categories, items));
        }

        static FactorSnapshot ReadLegacyServices<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int servicesCategory);
            reader.Read(out int count);
            var items = new List<ItemFactor>();
            for (int i = 0; i < count; i++)
            {
                reader.Read(out string key);
                reader.Read(out int factor);
                items.Add(new ItemFactor(key, factor));
            }
            return FactorSnapshot.ServicesOnly(servicesCategory, items);
        }

        protected override void OnUpdate()
        {
        }

        void Replace(FactorSnapshot snapshot)
        {
            Mod.Factors.Reset();
            Mod.Factors.CopyFrom(snapshot.ToTable());
            FactorApplier.RequestAll(World);
        }
    }
}
