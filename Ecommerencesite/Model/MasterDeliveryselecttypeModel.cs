using System.ComponentModel.DataAnnotations;

namespace Ecommerencesite.Model
{
          public class MasterDeliveryselecttypeModel
          {
                    [Key]
                    public int Deliveryselecttypeid { get; set; }
                    public string? Deliveryselecttype { get; set; } = null;  // delivery order seelct type 
          }
}
