"""Reproduce the two-year synthetic attendance fixture and its deliberately planted associations."""

import json
import math
from datetime import date, datetime, time, timedelta, timezone
from pathlib import Path


def generate() -> list[dict]:
    """Generate bounded synthetic relationships, controls and a fixed analytical acceptance case."""
    days = []
    start = date(2024, 11, 19)
    for offset in range(730):
        day = start + timedelta(days=offset)
        event = offset % 29 == 0
        weather_change = offset % 19 == 0
        holiday = (day.month == 12 and day.day >= 24) or (day.month == 7 and day.day <= 7)
        extended = offset % 13 == 0
        forecast = 40000 + (5500 if day.weekday() >= 5 else 0) + round(2500 * math.sin(offset * 2 * math.pi / 365))
        residual = (8500 if event else 0) + (4000 if holiday else 0)
        residual += (-6000 if weather_change else 0) + (2600 if extended else 0) + (offset * 137 % 1001 - 500)
        days.append({
            "id": offset + 1,
            "date": day.isoformat(),
            "forecastIssuedAt": datetime.combine(day - timedelta(days=1), time(12), timezone.utc).isoformat(),
            "forecast": forecast,
            "actual": forecast + residual,
            "eventType": "Evening entertainment" if event else "None",
            "expectedEventAttendance": 8500 if event else 0,
            "eventStartHour": 18 if event else 0,
            "forecastWeather": "Dry",
            "actualWeather": "Rain" if weather_change else "Dry",
            "holiday": holiday,
            "plannedHours": 15 if extended else 12,
        })
    days[-1].update(
        forecast=45000, actual=53000, eventType="Evening entertainment",
        expectedEventAttendance=8500, eventStartHour=18, actualWeather="Dry", holiday=False, plannedHours=12
    )
    return days


if __name__ == "__main__":
    root = Path(__file__).resolve().parents[1]
    target = root / "src" / "Forecast.Web" / "SeedData" / "attendance.json"
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(json.dumps(generate(), indent=2) + "\n", encoding="utf-8")
    print(f"Generated 730 synthetic daily records: {target.name}; no real attendance or personal data.")
