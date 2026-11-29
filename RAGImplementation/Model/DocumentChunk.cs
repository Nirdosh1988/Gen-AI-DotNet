using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAGImplementation.Model
{
    public class DocumentChunk
    {
        public int Id { get; set; }

        public int DocumentId { get; set; }

        public string Text { get; set; } = string.Empty;

        public int PageNumber { get; set; }

        public string FileName { get; set; } = string.Empty;

        public float[] Embedding { get; set; } = [];
    }
}
