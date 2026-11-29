namespace VoenmehEscape.Interfaces
{
    public interface ISerializable<T>
    {
        T Serialize();
        void Deserialize(T data);
    }
}