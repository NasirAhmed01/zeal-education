using System.Collections.Generic;
using ZealEducationManager.Models;

namespace ZealEducationManager.ViewModels
{
    public class AssignBatchesViewModel
    {
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }

        // All batches to display
        public List<BatchCheckbox> AllBatches { get; set; } = new List<BatchCheckbox>();
    }

    public class BatchCheckbox
    {
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public bool IsAssigned { get; set; } = false;
    }
}
