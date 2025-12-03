using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace data_projrct
{


    public class Word
    {
        public string Text { get; set; }
        public string Definition { get; set; }
        public bool IsFavorite { get; set; }
        public List<Word> wordsList = new List<Word>();
       
        
        
        public Word(string text, string definition)
        {
            Text = text;
            Definition = definition;
            IsFavorite = false;
        }

        

    }

}