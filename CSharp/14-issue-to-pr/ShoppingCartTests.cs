using IssueToPr;
using Xunit;

namespace IssueToPr.Tests;

public sealed class ShoppingCartTests
{
    [Fact]
    public void GetTotal_AppliesPercentageCouponAsPercentage()
    {
        var cart = new ShoppingCart();
        cart.AddItem("Mechanical Keyboard", 120.00m, 1);
        cart.AddItem("USB-C Cable", 15.00m, 2);
        cart.ApplyCoupon(new Coupon("SAVE10", 10m, IsPercentage: true));

        Assert.Equal(135.00m, cart.GetTotal());
    }

    [Fact]
    public void GetTotal_AppliesFlatCouponAsFlatAmount_AndNeverGoesBelowZero()
    {
        var cart = new ShoppingCart();
        cart.AddItem("USB-C Cable", 15.00m, 1);
        cart.ApplyCoupon(new Coupon("TAKE20", 20m, IsPercentage: false));

        Assert.Equal(0m, cart.GetTotal());
    }
}
