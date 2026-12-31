from decimal import Decimal

from pydantic import BaseModel, Field


class Holding(BaseModel):
    symbol: str = Field(min_length=1, max_length=20)
    quantity: Decimal = Field(gt=0)
    purchasePrice: Decimal = Field(ge=0)
    currentPrice: Decimal = Field(ge=0)


class PortfolioRequest(BaseModel):
    holdings: list[Holding] = Field(min_length=1)


class PortfolioSummary(BaseModel):
    totalMarketValue: Decimal
    totalCostBasis: Decimal
    unrealizedGainLoss: Decimal
    unrealizedGainLossPercent: Decimal