using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace PreviewTool.Web.Services
{
    public class AnimationStorage
    {
        private readonly IJSRuntime _js;
        public AnimationStorage(IJSRuntime js) { _js = js; }

        public async Task<string?> ReadSelectedJsonAsync(ChangeEventArgs e)
        {
            // Use JS to read file input (first file as text)
            return await _js.InvokeAsync<string?>("animationStorage.readFile", e.Value);
        }

        public void DownloadText(string filename, string content, string contentType)
        {
            _js.InvokeVoidAsync("animationStorage.downloadText", filename, content, contentType);
        }
    }
}


