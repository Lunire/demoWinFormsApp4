using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class TbBuy
{
    public int Id { get; set; }

    public int ProId { get; set; }

    public int CusId { get; set; }

    public DateTime Date { get; set; }

    public int number { get; set; }

    public virtual TbCustomer Cus { get; set; } = null!;

    public virtual TbProduct Pro { get; set; } = null!;
}
