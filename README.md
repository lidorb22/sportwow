# SportWow

An AI-powered online sports store, built as the final project for the course **Introduction to Computer Communications**.

## About the project

SportWow is a web shop with a product catalog, shopping cart, simulated checkout, order tracking, an administration area and an AI shopping assistant.

**Tech stack:** ASP.NET Core MVC (C#, .NET 10), Entity Framework Core with SQLite, cookie authentication, session, JavaScript (`fetch`), Bootstrap, Google Gemini API.

### Features

**Guests**
- Browse the catalog and product pages
- Search and filter by category, price, availability and discount
- Sort by price or popularity
- Add products to the cart
- Use the AI assistant

**Customers**
- Register and sign in (the guest cart is kept)
- Buy from the cart or with **Buy now**
- Pay through a simulated checkout
- View order history and order status

**Administrators**
- Dashboard with revenue, orders, customers and low-stock alerts
- Add, edit, hide and remove products, and add stock
- Manage categories and time-limited discounts (up to 7 days)
- View customers and their orders, and update order status

## Installation

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022, or any terminal
- A free Gemini API key from [Google AI Studio](https://aistudio.google.com/apikey)
- An internet connection (AI assistant and product images)

### 1. Clone the repository
```bash
git clone <repository-url>
cd <repository-folder>
```

### 2. Add your local settings
The administrator password and the API key are **not** stored in the repository.

In the folder that contains `appsettings.json`, create a file named `appsettings.Local.json`:

```json
{
  "Admin": {
    "Email": "admin@example.com",
    "Password": "choose-a-strong-password"
  },
  "Gemini": {
    "ApiKey": "your-gemini-api-key"
  }
}
```

The AI model name is set in `appsettings.json` under `Gemini:Model`.

### 3. Run the project
**Visual Studio:** open the solution and press **F5**.

**Terminal:** from the folder that contains the `.csproj` file:
```bash
dotnet dev-certs https
dotnet run --launch-profile https
```
Open the `https://` address shown in the terminal. Checkout requires HTTPS.

### First run
The database (`sportwow.db`) is created automatically, with 4 categories, 28 products and the administrator account from your local settings. No migrations or database server are needed.

To reset all data, stop the application, delete `sportwow.db` and run again. Sign out first.

## Running with WSL and Ubuntu

This project was developed on Windows 11 and **run through WSL with Ubuntu**. If Windows blocks the project from running (for example, a message that a `.dll` was blocked), use this method.

### 1. Install WSL with Ubuntu
Open **PowerShell as Administrator** and run:
```powershell
wsl --install -d Ubuntu-24.04
```
Restart the computer if asked. Then open **Ubuntu** from the Start menu and choose a user name and password.

### 2. Install .NET 10 inside Ubuntu
In the Ubuntu terminal:
```bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-10.0
dotnet --version
```
The version should start with `10.`.

### 3. Run the project

**Option A: Visual Studio.** Choose the **WSL** profile in the list next to the Run button, then press **F5**. Accept any prompt to install missing components.

**Option B: Ubuntu terminal.** Windows drives are available under `/mnt`. For example:
```bash
cd /mnt/c/Users/<your-user>/source/repos/<project-folder>
dotnet dev-certs https
dotnet run --launch-profile https
```
Open the `https://` address shown in the terminal in your Windows browser. If the browser warns about the development certificate, choose to continue to `localhost`.

## Using the store

| Task | How |
|---|---|
| Shop as a guest | Browse, filter and add items to the side cart |
| Create a customer account | Click the account icon, then **Create an account** |
| Buy | Open the cart, click **Checkout** and fill in the delivery details |
| Test a payment | Choose **Successful payment** or **Failed payment** on the checkout page |
| Follow an order | **My Orders** |
| Ask the assistant | Click **Ask Wow** |
| Manage the store | Sign in with the administrator account, then open **Dashboard** |

No real payment is made and no card details are collected.

## AI assistant

The browser sends the question to the server (`POST /Ai/Ask`, JSON). The server sends it to Gemini together with the available catalog. Gemini returns product IDs and explanations. The server checks every ID and takes prices and stock from the database. The API key never reaches the browser.

Example questions:
- `Recommend fitness gear under $50`
- `Compare <product name> with <product name>`

Each question is answered on its own, so include the product name.

If the assistant is unavailable, the chat shows an error and the rest of the store keeps working. The free Gemini tier has rate limits and can be busy at times; try again after a moment. Do not type personal information into the chat.

## Troubleshooting

| Problem | Solution |
|---|---|
| A `.dll` is blocked on Windows | Run with WSL, as described above |
| The assistant is unavailable | Check the API key and model name, then look for `AI request failed` in the application log |
| Cannot sign in as administrator | Check `appsettings.Local.json`, then reset the database |
| The application stops responding after sleep | Run `wsl --shutdown` in PowerShell and start again |
| Build errors after switching between Windows and WSL | Delete the `bin` and `obj` folders and build again |
