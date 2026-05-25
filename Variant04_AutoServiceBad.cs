using System;
using System.Collections.Generic;

namespace ReviewSamples.Modules.Variants
{
    public enum CustomerType
    {
        Regular,
        Vip
    }

    public class Variant04_Service
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    public class Variant04_OrderForm
    {
        public string Car { get; set; }
        public List<Variant04_Service> Items { get; set; } = new();
        public CustomerType Type { get; set; }
    }

    public class Variant04_ServiceCenterFixed
    {
        private const decimal RegularDiscount = 0.05m;
        private const decimal VipDiscount = 0.15m;
        private const decimal LargeOrderThreshold = 10000m;
        private const decimal LargeOrderBonus = 500m;

        public decimal Calc(Variant04_OrderForm orderForm)
        {
            if (orderForm == null)
                throw new ArgumentNullException(nameof(orderForm));
            if (orderForm.Items == null)
                return 0;

            decimal total = 0;
            foreach (var service in orderForm.Items)
            {
                if (service.Price < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");
                total += service.Price;
            }

            total -= GetDiscount(total, orderForm.Type);
            if (total > LargeOrderThreshold)
                total -= LargeOrderBonus;

            return total;
        }

        private decimal GetDiscount(decimal total, CustomerType type) => type switch
        {
            CustomerType.Regular => total * RegularDiscount,
            CustomerType.Vip => total * VipDiscount,
            _ => 0
        };
    }
}