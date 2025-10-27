window.animationStorage = {
    readFile: async function (inputEl) {
        try {
            const el = document.querySelector('input[type=file]');
            if (!el || !el.files || el.files.length === 0) return null;
            const file = el.files[0];
            return await file.text();
        } catch (e) { return null; }
    },
    downloadText: function (filename, content, contentType) {
        const blob = new Blob([content], { type: contentType || 'text/plain' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename || 'file.txt';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    }
};


