using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Model
{
    public class StoresModel
    {
        public int Store_Id { get; set; }
        public string Store_name { get; set; }
        public string Store_location { get; set; }
        public int Capacity { get; set; }
    }
}
