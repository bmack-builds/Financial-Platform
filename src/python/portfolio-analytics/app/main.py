from fastapi import FastAPI

from app.models import PortfolioRequest, PortfolioSummary
from app.calculations import calculate_portfolio


app = FastAPI(
    title="FinancialPlatform Portfolio Analytics",
    version="1.0.0"
)


@app.get("/health")
def health():
    return {"status": "healthy"}


@app.post( # decorator, tells FastAPI to execute analyze_portfolio() when an HTTP POST request arrives at that route.
    "/api/v1/portfolio/analyze",
    response_model=PortfolioSummary
)
def analyze_portfolio(portfolio: PortfolioRequest):
    return calculate_portfolio(portfolio)