using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantAPI.Models
{
    public class OrderMaster
    {
        [Key]
        public long OrderMasterId { get; set; }

        [Column(TypeName = "nvarchar(75)")]
        public string OrderNumber { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(75)")]
        public string PayMethod { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }



        public int CustomerId { get; set; }

        //Navigation Property
        public Customer Customer { get; set; }


        //Navigation Property
        public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        //when we do a get of OrderMaster by OrderMasterId,
        // a list of OrderDetail will return because this Navigation Property List<OrderDetail>


        // this is a new Property; so by specified [NotMapped],
        // we tell EF that on the NEXT Add migration & database update DO NOT MAP this PROPERTY to OrderMasters Table
        [NotMapped]
        public string DeletedOrderItemIds { get; set; }
    }
}
