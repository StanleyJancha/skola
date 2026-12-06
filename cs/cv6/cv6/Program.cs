// See https://aka.ms/new-console-template for more information

using cv6;

int [] a = {1,2,3};
int [] b = {4,5,6};

ArrayHelper.Swap<int>(a,0,1);

string s = string.Join(",", a);
Console.WriteLine(s);

var x = ArrayHelper.Concat(a,b);

string s1 = string.Join(",", x);
Console.WriteLine(s1);

cv6.KeyValuePair<int,bool> kv1 = new cv6.KeyValuePair<int, bool>(1,true);