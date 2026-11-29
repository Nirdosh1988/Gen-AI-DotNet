using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGImplementation.Model
{
    public class RagResponse
    {
        public string Answer { get; set; } = string.Empty;

        public List<Source> Sources { get; set; } = [];
    }

    public class Source
    {
        public string FileName { get; set; } = string.Empty;

        public int PageNumber { get; set; }

        public double Similarity { get; set; }
    }
}
