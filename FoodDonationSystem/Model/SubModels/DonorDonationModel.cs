using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodDonationSystem.Model.SubModels
{
    public class DonorDonationModel
    {
        public int Donation_Id { get; set; }
        public int No_of_Food_Packs { get; set; }
        public string Type_of_Food { get; set; }
        public int Donor_Id { get; set; }
    }
}
