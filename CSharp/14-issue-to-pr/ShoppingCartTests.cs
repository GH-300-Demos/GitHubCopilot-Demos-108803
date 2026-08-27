using IssueToPr;
using Xunit;

namespace IssueToPr.Tests;

/// <summary>
/// Regression tests for percentage and flat coupon behaviors in <see cref="ShoppingCart"/>.
/// </summary>
public sealed class ShoppingCartTests
{
    /// <summary>
    /// Verifies that percentage coupons are applied as a percentage of the subtotal.
    /// </summary>
    [Fact]
    public void GetTotal_AppliesPercentageCouponAsPercentage()
    {
        var cart = new ShoppingCart();
        cart.AddItem("Mechanical Keyboard", 120.00m, 1);
        cart.AddItem("USB-C Cable", 15.00m, 2);
        cart.ApplyCoupon(new Coupon("SAVE10", 10m, IsPercentage: true));

        Assert.Equal(135.00m, cart.GetTotal());
    }

    /// <summary>
    /// Verifies that flat coupons subtract a fixed amount and total is clamped to zero.
    /// </summary>
    [Fact]
    public void GetTotal_AppliesFlatCouponAsFlatAmount_AndNeverGoesBelowZero()
    {
        var cart = new ShoppingCart();
        cart.AddItem("USB-C Cable", 15.00m, 1);
        cart.ApplyCoupon(new Coupon("TAKE20", 20m, IsPercentage: false));

        Assert.Equal(0m, cart.GetTotal());
    }
}
