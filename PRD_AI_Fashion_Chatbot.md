# Product Requirements Document (PRD)
## AI-Powered Fashion Recommendation Chatbot — ASP.NET Core MVC

---

## 1. What is this project?

Build a website using ASP.NET Core MVC that has a chatbot on it.
The chatbot talks to the user, asks them questions about their fashion preferences, and then suggests products that match their taste.
The chatbot uses an external AI language model API to understand the user and generate recommendations.
This is an academic assignment prototype. It does not need to be a real product.

---

## 2. Who is the user?

A person visiting a fashion e-commerce website who wants help finding clothes or accessories that match their style.

---

## 3. What should the app do? (Features)

### 3.1 Chat Interface
- Show a chat window on the main page of the website.
- The chatbot sends the first message automatically when the page loads.
- The user types their reply and the chatbot responds.
- Messages from the user and bot should appear in a clean back-and-forth format.
- No page reload should happen when sending or receiving messages. Use JavaScript Fetch for this.

### 3.2 Preference Collection Flow
The chatbot must ask the user the following questions one by one:

1. "What is your preferred style?" (Options: Casual, Formal, Streetwear, Traditional, Sporty)
2. "What colours do you usually prefer?" (Example: black, white, pastels, bright colours)
3. "What is your gender?" (Male, Female, Unisex)
4. "What is your budget range?" (Below 500, 500–1500, Above 1500 — in INR)
5. "What occasion are you shopping for?" (Daily wear, Office, Party, Festival, Gym)

After all 5 answers are collected, send them to the AI API with the product list and get recommendations.

### 3.3 Product Catalogue
- Keep a static list of at least 15 fashion products inside the C# code.
- Each product must have: Name, Category, Price (INR), Description, Tags (style/colour/occasion keywords).
- Example products: white formal shirt, black casual hoodie, floral kurti, jogger pants, party dress, etc.
- This list gets passed to the AI API as context so it can pick the best matches.

### 3.4 AI API Integration
- When all 5 preferences are collected, call the external AI language model API.
- Send a prompt that includes:
  - The user's 5 answers
  - The full product list with names, prices, and tags
  - Instruction: "Based on the user preferences below, recommend 3 products from the list. For each product give the name, price, and one line reason why it matches."
- Display the AI's response inside the chat window.

### 3.5 Session Management
- Store the conversation history in ASP.NET Core session.
- This way the chatbot remembers what the user already answered within the same browser session.

### 3.6 Error Handling
- If the AI API call fails, show this message in the chat: "Sorry, I could not fetch recommendations right now. Please try again."
- Do not crash or show a server error to the user.

---

## 4. What the app does NOT need to do

- No user login or registration
- No database — product list is hardcoded
- No payment or cart
- No mobile responsiveness required (desktop browser is enough)
- No real product images needed
- No admin panel
- No multi-language support

---

## 5. Pages / Routes

| Page | URL | What it does |
|------|-----|--------------|
| Home / Chat Page | `/` or `/chat` | Shows the chat interface |
| Chat API Endpoint | `/chat/send` (POST) | Receives user message, returns bot reply as JSON |

Only two routes needed.

---

## 6. Tech Stack

| Part | Technology |
|------|------------|
| Framework | ASP.NET Core MVC (.NET 8) |
| Language | C# |
| Front End | HTML, CSS, JavaScript (Fetch API) |
| AI | External AI Language Model API (HTTP POST) |
| Session | ASP.NET Core built-in Session |
| IDE | Visual Studio 2022 |

---

## 7. Project Folder Structure

```
FashionChatbot/
├── Controllers/
│   └── ChatController.cs        — handles chat routes and API calls
├── Models/
│   └── Product.cs               — product model (name, price, tags, etc.)
│   └── ChatMessage.cs           — message model (role, content)
├── Services/
│   └── AIService.cs             — handles HTTP call to AI API
│   └── ProductService.cs        — returns the static product list
├── Views/
│   └── Chat/
│       └── Index.cshtml         — the chat page UI
├── wwwroot/
│   └── css/style.css            — basic chat styling
│   └── js/chat.js               — JavaScript for sending messages
├── appsettings.json             — stores API key and endpoint
└── Program.cs                   — app setup, session config
```

---

## 8. How the chat flow works (step by step)

```
1. User opens the website
2. Chat page loads
3. Chatbot sends first message: "Hi! I am your personal style assistant. Let me help you find the perfect outfit."
4. Chatbot asks Question 1
5. User replies
6. Chatbot asks Question 2
7. User replies
8. ... continues until Question 5 is answered
9. Chatbot says: "Great! Let me find the best picks for you..."
10. App calls AI API with preferences + product list
11. AI returns 3 product recommendations
12. Chatbot displays recommendations in the chat
13. Done
```

---

## 9. AI Prompt Template

Use this exact structure when calling the AI API:

```
System: You are a fashion recommendation assistant. You will be given a list of products and a user's style preferences. Your job is to recommend exactly 3 products from the list that best match the user. For each product, mention the product name, price, and one short sentence explaining why it matches.

User:
Here are the available products:
[INSERT PRODUCT LIST HERE — name, price, tags for each]

Here are the user's preferences:
- Style: [answer]
- Colour preference: [answer]
- Gender: [answer]
- Budget: [answer]
- Occasion: [answer]

Please recommend 3 products from the list above.
```

---

## 10. API Configuration

Store in `appsettings.json`:
```json
{
  "AISettings": {
    "ApiKey": "YOUR_API_KEY_HERE",
    "Endpoint": "YOUR_API_ENDPOINT_HERE",
    "Model": "YOUR_MODEL_NAME_HERE"
  }
}
```

Read in code using `IConfiguration`. Do not hardcode the API key anywhere.

---

## 11. Definition of Done (when is the assignment complete?)

- [ ] Chat page loads and chatbot sends first message
- [ ] All 5 questions are asked one by one
- [ ] User answers are stored in session
- [ ] AI API is called after 5th answer
- [ ] 3 product recommendations are shown in chat
- [ ] Error message shows if API fails
- [ ] No hardcoded API key in source code
- [ ] App runs locally without errors

---
