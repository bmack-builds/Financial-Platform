from decimal import Decimal

from app.models import Holding, PortfolioRequest
from app.calculations import calculate_portfolio


def test_calculate_portfolio():

    portfolio = PortfolioRequest(
        holdings=[
            Holding(
                symbol="MSFT",
                quantity=Decimal("10"),
                purchasePrice=Decimal("300"),
                currentPrice=Decimal("350")
            ),
            Holding(
                symbol="AAPL",
                quantity=Decimal("5"),
                purchasePrice=Decimal("150"),
                currentPrice=Decimal("200")
            )
        ]
    )

    result = calculate_portfolio(portfolio)

    assert result.totalMarketValue == Decimal("4500")
    assert result.totalCostBasis == Decimal("3750")
    assert result.unrealizedGainLoss == Decimal("750")
    assert result.unrealizedGainLossPercent == Decimal("20.00")