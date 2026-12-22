using Colossal.Serialization.Entities;
using Unity.Entities;

namespace JobMultiplier.Components
{
    public struct CompanyBaseline : IComponentData, IQueryTypeParameter, ISerializable
    {
        public const int kVersion = 1;

        public Entity m_Property;

        public int m_Original;

        public CompanyBaseline(Entity property, int original)
        {
            m_Property = property;
            m_Original = original;
        }

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kVersion);
            writer.Write(m_Property);
            writer.Write(m_Original);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int version);
            reader.Read(out m_Property);
            reader.Read(out m_Original);
            if (version < 1)
            {
                m_Property = Entity.Null;
                m_Original = 0;
            }
        }
    }
}
