using System;
using System.Collections.Generic;
using System.Text;

namespace Tutorial10
{
    public class DictionaryStatistics
    {
        public static KeyValuePair<string,int> WordFrequency(string text)
        {
            List<string> words = new List<string>(text.Split(' '));
            
            Dictionary<string, int> dictionary = new Dictionary<string, int>();

            int maxCount = 0;
            string finalWord = "";

            foreach (string word in words)
            {
                string w = word;
                int count;
                if (!dictionary.TryAdd(w, 1))
                {
                    dictionary[w]++;
                }

                if (dictionary[w] > maxCount)
                {
                    maxCount = dictionary[w];
                    finalWord = w;
                }
            }
            
            return new KeyValuePair<string, int>(finalWord,maxCount);
        }



    }
}
