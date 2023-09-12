using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Model.SubModels
{
    public class FoodReceiverModel
    {
        public int Receiver_Id { get; set; }
        public int Needy_Id { get; set;}
        public DateTime Date_of_Food { get; set; }
        public int No_of_Food { get; set; }
    }
}
