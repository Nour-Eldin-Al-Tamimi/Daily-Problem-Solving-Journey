public static int simpleArraySum(List<int> ar)
    {
        
        
        int sum = 0;
        for(int j =0; j < ar.Count; j++)
        {
            sum += ar[j];
        }
        
        return sum;
    }
