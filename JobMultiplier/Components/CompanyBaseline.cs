using Colossal.Serialization.Entities;
using Unity.Entities;

namespace JobMultiplier.Components
{
    [FormerlySerializedAs("JobMultiplier.Components.CompanyBaseline, JobMultiplier")]
    public struct CompanyBaseline : IComponentData, IQueryTypeParameter, ISerializable
    {
        public const int kVersion = 2;

        public Entity m_Property;

        public int m_Original;

        public int m_Target;

        public CompanyBaseline(Entity property, int original, int target)
        {
            m_Property = property;
            m_Original = original;
            m_Target = target;
        }

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kVersion);
            writer.Write(m_Property);
            writer.Write(m_Original);
            writer.Write(m_Target);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int version);
            reader.Read(out m_Property);
            reader.Read(out m_Original);
            if (version >= 2)
            {
                reader.Read(out m_Target);
            }
            else
            {
                m_Target = 0;
            }
            if (version < 1)
            {
                m_Property = Entity.Null;
                m_Original = 0;
            }
        }
    }
}
