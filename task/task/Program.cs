// See https://aka.ms/new-console-template for more information


//int[] arr = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };

//int maxDistance = 0;

//for (int i = 0; i < arr.Length; i++)
//{
//    for (int j = i + 1; j < arr.Length; j++)
//    {
//        if (arr[i] == arr[j])
//        {
//            int distance = j - i - 1;
//            if (distance > maxDistance)
//                maxDistance = distance;
//        }
//    }
//}

//Console.WriteLine(maxDistance);

int[] arr = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
int maxDistance = 0;
for (int i = 0; i < arr.Length; i++)
{
    for(int j=i+1; j < arr.Length; j++)
    {
        if(arr[j] == arr[i])
        {
            int distance = j - i - 1;
            if(distance > maxDistance)
            {
                maxDistance = distance;
            }
        }
    }
}
Console.WriteLine(maxDistance);



string input = "this is a test";

string[] words = input.Split(' ');
Array.Reverse(words);

Console.WriteLine(string.Join(" ", words));



string inp = "all your based";
string[] words2 = inp.Split(" ");
Array.Reverse(words2);
Console.WriteLine(string.Join(" ",words2));




