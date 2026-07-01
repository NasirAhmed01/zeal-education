using Microsoft.AspNetCore.Mvc.Rendering;
using ZealEducationManager.Models;
using System.Collections.Generic;

namespace ZealEducationManager.ViewModels
{
    public class BatchCreateViewModel
    {
        public Batch Batch { get; set; } = new Batch();

        public List<SelectListItem> Courses { get; set; } = new List<SelectListItem>();

        public List<SelectListItem> Faculties { get; set; } = new List<SelectListItem>();
    }
}
