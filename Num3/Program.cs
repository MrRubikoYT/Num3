long a = 600851475143;
for (long i = 1; i <= a; i++)
{
    if (a % i == 0)
    {
        if (c(i))
        {
            Console.WriteLine(i);
        }
    }
}
bool c(long i)
{
    if (i < 2) return false;

    for (long j = 2; j < i; j++)
    {
        if (i % j == 0)
            return false;
    }

    return true;
}