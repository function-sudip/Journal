let quill;

window.initQuill = (editorId) => {
    quill = new Quill(`#${editorId}`, {
        theme: "snow",
        modules: {
            toolbar: [
                ["bold", "italic", "underline"],
                [{ list: "ordered" }, { list: "bullet" }],
                [{ header: [1, 2, false] }],
                ["clean"]
            ]
        }
    })
};

window.getQuillHtml = () => {
    return quill.root.innerHTML;
};

window.setQuillHtml = (html) => {
    quill.clipboard.dangerouslyPasteHTML(html);
};


window.destroyQuill = () => {
    if (!quill) return;

    // Remove toolbar + editor content
    quill.root.innerHTML = "";
    const toolbar = quill.container.previousSibling;
    if (toolbar) toolbar.remove();

    quill = null;
};