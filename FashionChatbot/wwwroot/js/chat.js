// wwwroot/js/chat.js
// Client-side chat logic for StyleBot.
// Uses the Fetch API to send messages and receive bot replies without page reload.

(function () {
    'use strict';

    const chatWindow      = document.getElementById('chatWindow');
    const userInput       = document.getElementById('userInput');
    const sendBtn         = document.getElementById('sendBtn');
    const typingIndicator = document.getElementById('typingIndicator');

    // ── appendMessage ─────────────────────────────────────────────────────────
    // Creates a message bubble div and appends it to the chat window.
    // role: "user" → right-aligned navy bubble
    // role: "assistant" → left-aligned white bubble
    function appendMessage(role, text) {
        const bubble = document.createElement('div');
        bubble.classList.add('message');
        bubble.classList.add(role === 'user' ? 'user-message' : 'bot-message');
        bubble.textContent = text;

        // Insert before the typing indicator so it always stays last
        chatWindow.insertBefore(bubble, typingIndicator);

        scrollToBottom();
    }

    // ── scrollToBottom ────────────────────────────────────────────────────────
    function scrollToBottom() {
        chatWindow.scrollTop = chatWindow.scrollHeight;
    }

    // ── sendMessage ───────────────────────────────────────────────────────────
    // Reads the input, posts to /chat/send, and appends the bot's reply.
    async function sendMessage() {
        const text = userInput.value.trim();
        if (!text) return;

        // Show user's message immediately and clear the input
        appendMessage('user', text);
        userInput.value = '';

        // Show typing indicator while waiting for the server
        typingIndicator.style.display = 'block';
        scrollToBottom();

        // Disable input while waiting to prevent double-sends
        userInput.disabled = true;
        sendBtn.disabled   = true;

        try {
            const response = await fetch('/chat/send', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ userMessage: text })
            });

            if (!response.ok) {
                throw new Error('Server returned ' + response.status);
            }

            const data = await response.json();
            appendMessage('assistant', data.reply);

        } catch (err) {
            appendMessage('assistant', 'Sorry, something went wrong. Please try again.');
        } finally {
            // Always hide indicator and re-enable input, even on error
            typingIndicator.style.display = 'none';
            userInput.disabled = false;
            sendBtn.disabled   = false;
            userInput.focus();
        }
    }

    // ── Event listeners ───────────────────────────────────────────────────────
    document.addEventListener('DOMContentLoaded', function () {

        // Send on button click
        sendBtn.addEventListener('click', sendMessage);

        // Send on Enter key (Shift+Enter does nothing extra — single-line input)
        userInput.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                sendMessage();
            }
        });

        // Scroll to the bottom on load so the latest server-rendered message is visible
        scrollToBottom();

        // Give focus to the input immediately
        userInput.focus();
    });

}());
