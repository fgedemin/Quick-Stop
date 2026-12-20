# Quick-Stop
A Windows Forms hotel booking desktop application for browsing hotels, inspecting room details, and creating or looking up reservations.
- Filter hotels by location and guest capacity, and sort listings by name, price, or rating
- View room descriptions, amenities, pricing, and photos
- Create reservations with automatic cost calculation and look up existing bookings

## Prerequisites & Build
- Windows with [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual studio (or `dotnet` CLI)
Open `QuickStop.sln` and build/run the `QuickStop.Client` startup project, or run `dotnet run --project QuickStop.Client`.

## Usage
1. Choose a location, guest count, and sort order on the main window to filter available hotels.
2. Select a hotel card to view its room details, amenities, and photos.
3. Click **Book Now**, set the guest count and check-in/check-out dates, and click **Reserve**. A reference booking code will be generated.
4. To view existing booking, enter the reference booking code on the lookup field to review the reservation in read-only mode.

## Project Structure
- `QuickStop.Client`: Windows Forms UI structured with Model-View-Presenter (MVP)
- `QuickStop.Domain`: Data structure domain models
- `QuickStop.Infrastructure`: Embedded seed catalog, flat-file persistence, and repository implementations
- `QuickStop.Components`: Booking reference generator, base64 image conversion, and shared helpers

## Limitations
- hotel listings are fixed to a bundled catalog of four locations
- Check-in dates are restricted to today or later, so looking up older booking clamps its displayed check-in date
