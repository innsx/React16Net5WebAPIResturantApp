using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantAPI.Models
{
    public class OrderDetail
    {
        [Key]
        public long OrderDetailId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FoodItemPrice { get; set; }
        public int Quantity { get; set; }


        public long OrderMasterId { get; set; }

        public int FoodItemId { get; set; }

        //Navigation Property
        public FoodItem FoodItem { get; set; }


    }
}
