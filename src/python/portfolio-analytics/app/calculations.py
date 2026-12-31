from decimal import Decimal

from app.models import PortfolioRequest, PortfolioSummary


def calculate_portfolio(
    portfolio: PortfolioRequest
) -> PortfolioSummary:

    total_market_value = Decimal("0")
    total_cost_basis = Decimal("0")

    for holding in portfolio.holdings:

        market_value = (
            holding.quantity * holding.currentPrice
        )

        cost_basis = (
            holding.quantity * holding.purchasePrice
        )

        total_market_value += market_value
        total_cost_basis += cost_basis

    gain_loss = total_market_value - total_cost_basis

    if total_cost_basis > 0:
        gain_loss_percent = (
            gain_loss / total_cost_basis
        ) * Decimal("100")
    else:
        gain_loss_percent = Decimal("0")

    return PortfolioSummary(
        totalMarketValue=total_market_value,
        totalCostBasis=total_cost_basis,
        unrealizedGainLoss=gain_loss,
        unrealizedGainLossPercent=round(gain_loss_percent, 2)
    )