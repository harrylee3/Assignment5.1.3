// Given an integer array nums, return true if any value
// appears at least twice in the array, and return false if every element is distinct.

int[] arr1 = new int[] { 10, 20, 30, 40, 50, 50 };

Console.WriteLine(IsNumbersDistinct(arr1));
static bool IsNumbersDistinct (int[] arr)
{
    Dictionary <int, int> elementCount = new Dictionary<int, int> ();

    foreach (int num in arr)
    {
        if (!elementCount.ContainsKey(num))
        {
            elementCount[num] = 1;
        }
        else
        {
            return true;
        }
    }

    return false;
}

