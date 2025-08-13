import { Component, ElementRef, ViewChild } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { marked } from 'marked';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
@Component({
  selector: 'app-chatbot',
  templateUrl: './chatbot.component.html',
  styleUrls: ['./chatbot.component.scss']
})
export class ChatbotComponent {
  messages: { sender: string, text: any }[] = [];
  userInput: string = '';
isLoading=false;
  @ViewChild('scrollMe') private myScrollContainer!: ElementRef;
  constructor(private http: HttpClient,private sanitizer: DomSanitizer) {}
 
  sendMessage() {
    this.scrollToBottom();
    if (this.userInput.trim()) {
          this.isLoading=true;
      this.messages.push({ sender: 'user', text: this.userInput });
      this.http.post('https://localhost:44334/api/NL2SQL/generate', { Prompt: this.userInput , AppContext :{ "client":"Demo"} })
        .subscribe((response: any) => {
           this.isLoading=false;
          const symessage = response.message;
            this.parseMarkdownAsync(symessage).then(html => {
        var convertedHtml = this.sanitizer.bypassSecurityTrustHtml( html);

          this.messages.push({ sender: 'bot', text: convertedHtml  });
            });
                this.scrollToBottom();
        });
      this.userInput = '';
    }
  }

  scrollToBottom(): void {
    try {
      setTimeout(() => {
      this.myScrollContainer.nativeElement.scrollTop = this.myScrollContainer.nativeElement.scrollHeight;
      },200);
    } catch (err) {
      console.error('Scroll failed:', err);
    }
  }

    parseMarkdownAsync(markdown: string): Promise<string> {
  return new Promise((resolve) => {
    const html = marked.parse(markdown);
    resolve(html);
  });
}
}
