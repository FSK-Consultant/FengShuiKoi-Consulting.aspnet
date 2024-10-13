using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Feng_Shui_Koi.Domain.Models
{
    public class AdvertisingReport
    {
        public DateTime Date { get; set; }
        public int AllPosts { get; set; }
        public int ApprovedPosts { get; set; }
        public int DeclinedPosts { get; set; }
        public int PendingPosts { get; set; }
    }
}