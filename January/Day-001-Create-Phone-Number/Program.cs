static string CreatePhoneNumber(int[] numbers) {
    // Your solution here
   string num = "";
   for(int i =0; i < 10 ; i++)
   {
    num += numbers[i].ToString();
   }    
    return "(" + num.Substring(0, 3) + ") " + num.Substring(3, 3)+"-" +num.Substring(6, 4);
}
