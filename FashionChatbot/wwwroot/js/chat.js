// wwwroot/js/chat.js
// Client-side chat logic for StyleBot.
// Handles plain-text bot replies AND JSON product recommendation arrays.

(function () {
    'use strict';

    const chatWindow      = document.getElementById('chatWindow');
    const userInput       = document.getElementById('userInput');
    const sendBtn         = document.getElementById('sendBtn');
    const typingIndicator = document.getElementById('typingIndicator');

    // Grey placeholder shown when a product image fails to load or imageUrl is empty
    const PLACEHOLDER_IMG =
        "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='140' height='160'%3E" +
        "%3Crect width='140' height='160' fill='%23e8eaf0'/%3E" +
        "%3Ctext x='70' y='88' text-anchor='middle' fill='%23a0aab8' " +
        "font-size='12' font-family='sans-serif'%3ENo image%3C/text%3E%3C/svg%3E";

    // ── appendMessage ─────────────────────────────────────────────────────────
    // Creates a plain-text message bubble and inserts it before the typing indicator.
    function appendMessage(role, text) {
        const bubble = document.createElement('div');
        bubble.classList.add('message');
        bubble.classList.add(role === 'user' ? 'user-message' : 'bot-message');
        bubble.textContent = text;
        chatWindow.insertBefore(bubble, typingIndicator);
        scrollToBottom();
    }

    // ── scrollToBottom ────────────────────────────────────────────────────────
    function scrollToBottom() {
        chatWindow.scrollTop = chatWindow.scrollHeight;
    }

    // ── fetchProductDetails ───────────────────────────────────────────────────
    // Calls /chat/fetchProducts for a single product search query.
    // Always resolves — returns { imageUrl: '', productUrl: '' } on any failure.
    async function fetchProductDetails(searchQuery) {
        try {
            const res = await fetch('/chat/fetchProducts', {
                method:  'POST',
                headers: { 'Content-Type': 'application/json' },
                body:    JSON.stringify({ searchQuery })
            });
            if (!res.ok) return { imageUrl: '', productUrl: '' };
            return await res.json();
        } catch {
            return { imageUrl: '', productUrl: '' };
        }
    }

    // ── buildProductCard ──────────────────────────────────────────────────────
    // Builds a single product card DOM element from product data + fetched details.
    function buildProductCard(product, details) {
        const card = document.createElement('div');
        card.classList.add('product-card');

        // Product image
        const img = document.createElement('img');
        img.alt     = product.name;
        img.src     = details.imageUrl || PLACEHOLDER_IMG;
        img.onerror = () => { img.src = PLACEHOLDER_IMG; };

        // Name
        const name = document.createElement('div');
        name.classList.add('product-name');
        name.textContent = product.name;

        // Price
        const price = document.createElement('div');
        price.classList.add('product-price');
        price.textContent = product.price;

        // Reason
        const reason = document.createElement('div');
        reason.classList.add('product-reason');
        reason.textContent = product.reason;

        // Buy Now button
        const btn = document.createElement('button');
        btn.classList.add('buy-btn');
        if (details.productUrl) {
            btn.textContent = 'Buy Now';
            btn.addEventListener('click', function () {
                window.open(details.productUrl, '_blank', 'noopener,noreferrer');
            });
        } else {
            btn.textContent = 'Link unavailable';
            btn.disabled    = true;
        }

        card.appendChild(img);
        card.appendChild(name);
        card.appendChild(price);
        card.appendChild(reason);
        card.appendChild(btn);

        return card;
    }

    // ── handleProductRecommendations ──────────────────────────────────────────
    // Parses the JSON array from Gemini, fetches images for all 3 products in
    // parallel, then renders a flex row of product cards into the chat window.
    async function handleProductRecommendations(jsonText) {
        let products;
        try {
            products = JSON.parse(jsonText);
        } catch {
            // Parsing failed — show the raw text as a fallback
            appendMessage('assistant', jsonText);
            return;
        }

        if (!Array.isArray(products) || products.length === 0) {
            appendMessage('assistant', jsonText);
            return;
        }

        // Show a lead-in message before the cards
        appendMessage('assistant', 'Here are your top 3 picks based on your style!');

        // Fetch all product images in parallel (typing indicator stays visible during this)
        const detailsArray = await Promise.all(
            products.map(p => fetchProductDetails(p.searchQuery || p.name))
        );

        // Build and insert the card container
        const container = document.createElement('div');
        container.classList.add('product-cards-container');

        products.forEach(function (product, i) {
            container.appendChild(buildProductCard(product, detailsArray[i]));
        });

        chatWindow.insertBefore(container, typingIndicator);
        scrollToBottom();
    }

    // ── sendMessage ───────────────────────────────────────────────────────────
    // Reads the input, posts to /chat/send, and handles the reply.
    // If the reply is a JSON array it renders product cards; otherwise plain text.
    async function sendMessage() {
        const text = userInput.value.trim();
        if (!text) return;

        appendMessage('user', text);
        userInput.value        = '';
        typingIndicator.style.display = 'block';
        scrollToBottom();
        userInput.disabled = true;
        sendBtn.disabled   = true;

        try {
            const response = await fetch('/chat/send', {
                method:  'POST',
                headers: { 'Content-Type': 'application/json' },
                body:    JSON.stringify({ userMessage: text })
            });

            if (!response.ok) throw new Error('Server returned ' + response.status);

            const data  = await response.json();
            const reply = data.reply.trim();

            if (reply.startsWith('[')) {
                // JSON product array — keep the typing indicator up while fetching images
                await handleProductRecommendations(reply);
            } else {
                appendMessage('assistant', reply);
            }

        } catch (err) {
            appendMessage('assistant', 'Sorry, something went wrong. Please try again.');
        } finally {
            // Always restore UI state — even if image fetching failed
            typingIndicator.style.display = 'none';
            userInput.disabled = false;
            sendBtn.disabled   = false;
            userInput.focus();
        }
    }

    // ── Event listeners ───────────────────────────────────────────────────────
    document.addEventListener('DOMContentLoaded', function () {
        sendBtn.addEventListener('click', sendMessage);

        userInput.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                sendMessage();
            }
        });

        scrollToBottom();
        userInput.focus();
    });

}());
