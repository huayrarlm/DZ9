namespace tumakov
{
    interface ICipher
    {
        void Encode(string str);
        void Decode(string str);
    }
}
