$(document).ready(function() {
    const $chatbotWidget = $('#chatbotWidget');
    const $chatbotWindow = $('#chatbotWindow');
    const $chatbotToggleBtn = $('#chatbotToggleBtn');
    const $chatbotCloseBtn = $('#closeChatbotBtn');
    const $chatbotClearBtn = $('#clearChatBtn');
    const $chatbotMessages = $('#chatbotMessages');
    const $chatbotInput = $('#chatbotInput');
    const $chatbotSendBtn = $('#chatbotSendBtn');
    const $chatbotVoiceBtn = $('#chatbotVoiceBtn');

    let isOpen = false;
    let isLoading = false;
    let isRecording = false;
    let recognition = null;
    let synth = window.speechSynthesis;
    let isSpeaking = false;
    let vietnameseVoices = []; // Lưu danh sách giọng tiếng Việt
    let speechQueue = []; // Queue để đảm bảo đọc tuần tự

    // Toggle chatbot window
    $chatbotToggleBtn.on('click', function() {
        toggleChatbot();
    });

    $chatbotCloseBtn.on('click', function() {
        closeChatbot();
    });

    // Send message
    $chatbotSendBtn.on('click', function() {
        sendMessage(false); // false = từ text input
    });

    $chatbotInput.on('keypress', function(e) {
        if (e.which === 13 && !e.shiftKey) {
            e.preventDefault();
            sendMessage(false); // false = từ text input
        }
    });

    // Clear chat
    $chatbotClearBtn.on('click', function() {
        if (confirm('Bạn có chắc muốn xóa toàn bộ lịch sử trò chuyện?')) {
            clearChat();
        }
    });

    // Initialize Speech Recognition
    function initSpeechRecognition() {
        if (!('webkitSpeechRecognition' in window) && !('SpeechRecognition' in window)) {
            console.warn('Trình duyệt không hỗ trợ nhận diện giọng nói');
            $chatbotVoiceBtn.prop('disabled', true).attr('title', 'Trình duyệt không hỗ trợ');
            return false;
        }

        const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
        recognition = new SpeechRecognition();
        recognition.lang = 'vi-VN'; // Tiếng Việt
        recognition.continuous = false;
        recognition.interimResults = false;

        recognition.onstart = function() {
            isRecording = true;
            $chatbotVoiceBtn.addClass('recording');
            $chatbotVoiceBtn.find('i').removeClass('bi-mic').addClass('bi-mic-fill');
            $chatbotVoiceBtn.attr('title', 'Đang nghe...');
        };

        recognition.onresult = function(event) {
            const transcript = event.results[0][0].transcript;
            $chatbotInput.val(transcript);
            stopRecording();
            // Tự động gửi tin nhắn sau khi nhận diện
            setTimeout(() => {
                sendMessage(true); // true = từ voice
            }, 300);
        };

        recognition.onerror = function(event) {
            console.error('Lỗi nhận diện giọng nói:', event.error);
            stopRecording();
            
            let errorMsg = 'Không thể nhận diện giọng nói. ';
            switch(event.error) {
                case 'no-speech':
                    errorMsg = 'Không phát hiện giọng nói. Vui lòng thử lại.';
                    break;
                case 'audio-capture':
                    errorMsg = 'Không thể truy cập microphone. Vui lòng kiểm tra quyền truy cập.';
                    break;
                case 'not-allowed':
                    errorMsg = 'Quyền truy cập microphone bị từ chối. Vui lòng cấp quyền trong cài đặt trình duyệt.';
                    break;
            }
            addMessage(errorMsg, 'bot');
        };

        recognition.onend = function() {
            stopRecording();
        };

        return true;
    }

    // Voice button click handler
    $chatbotVoiceBtn.on('click', function() {
        if (isLoading) {
            return;
        }

        if (!recognition && !initSpeechRecognition()) {
            return;
        }

        if (isRecording) {
            recognition.stop();
        } else {
            try {
                recognition.start();
            } catch (error) {
                console.error('Lỗi khi bắt đầu nhận diện:', error);
                addMessage('Không thể bắt đầu nhận diện giọng nói. Vui lòng thử lại.', 'bot');
            }
        }
    });

    function stopRecording() {
        isRecording = false;
        $chatbotVoiceBtn.removeClass('recording');
        $chatbotVoiceBtn.find('i').removeClass('bi-mic-fill').addClass('bi-mic');
        $chatbotVoiceBtn.attr('title', 'Nói chuyện');
        if (recognition) {
            try {
                recognition.stop();
            } catch (e) {
                // Ignore errors when stopping
            }
        }
    }

    // Load và tìm giọng tiếng Việt tốt nhất
    function loadVietnameseVoices() {
        if (!synth) return;
        
        // Đảm bảo voices đã được load
        let voices = synth.getVoices();
        
        // Nếu chưa có voices, đợi một chút rồi thử lại
        if (voices.length === 0) {
            setTimeout(() => {
                voices = synth.getVoices();
                if (voices.length > 0) {
                    findVietnameseVoices(voices);
                }
            }, 100);
            return;
        }
        
        findVietnameseVoices(voices);
    }

    function findVietnameseVoices(voices) {
        // Tìm giọng tiếng Việt với nhiều tiêu chí
        vietnameseVoices = voices.filter(voice => {
            const lang = voice.lang.toLowerCase().trim();
            const name = voice.name.toLowerCase().trim();
            
            // Kiểm tra theo mã ngôn ngữ (ưu tiên nhất)
            if (lang === 'vi-vn' || lang === 'vi' || lang.startsWith('vi-')) {
                return true;
            }
            
            // Kiểm tra theo tên giọng Microsoft (giọng tiếng Việt chuẩn nhất)
            if (name.includes('microsoft mai') || name.includes('microsoft nam')) {
                return true;
            }
            
            // Kiểm tra theo tên giọng khác
            const vietnameseKeywords = [
                'vietnamese', 'viet nam', 'việt nam', 'vietnam',
                'tiếng việt', 'tieng viet', 'viet', 'việt',
                'mai', 'nam' // Microsoft Mai và Microsoft Nam
            ];
            
            for (let keyword of vietnameseKeywords) {
                if (name.includes(keyword)) {
                    return true;
                }
            }
            
            return false;
        });
        
        // Nếu vẫn không tìm thấy, thử tìm theo locale code
        if (vietnameseVoices.length === 0) {
            vietnameseVoices = voices.filter(voice => {
                const lang = voice.lang.toLowerCase().trim();
                // Một số hệ thống có thể dùng mã khác
                return lang.includes('vi') || lang === 'vn';
            });
        }
        
        // Sắp xếp theo độ ưu tiên: Microsoft Mai/Nam > vi-VN > vi > các giọng khác
        vietnameseVoices.sort((a, b) => {
            const aName = a.name.toLowerCase();
            const bName = b.name.toLowerCase();
            const aLang = a.lang.toLowerCase().trim();
            const bLang = b.lang.toLowerCase().trim();
            
            // Ưu tiên cao nhất: Microsoft Mai hoặc Microsoft Nam (giọng tiếng Việt chuẩn nhất)
            const aIsMicrosoft = aName.includes('microsoft mai') || aName.includes('microsoft nam');
            const bIsMicrosoft = bName.includes('microsoft mai') || bName.includes('microsoft nam');
            if (aIsMicrosoft && !bIsMicrosoft) return -1;
            if (!aIsMicrosoft && bIsMicrosoft) return 1;
            
            // Ưu tiên Microsoft Mai (nữ) hơn Microsoft Nam
            if (aName.includes('microsoft mai') && bName.includes('microsoft nam')) return -1;
            if (aName.includes('microsoft nam') && bName.includes('microsoft mai')) return 1;
            
            // Sau đó ưu tiên vi-VN
            if (aLang === 'vi-vn' && bLang !== 'vi-vn') return -1;
            if (aLang !== 'vi-vn' && bLang === 'vi-vn') return 1;
            
            // Sau đó ưu tiên vi
            if (aLang === 'vi' && bLang !== 'vi') return -1;
            if (aLang !== 'vi' && bLang === 'vi') return 1;
            
            // Ưu tiên giọng nữ
            const aIsFemale = aName.includes('female') || aName.includes('nữ') || aName.includes('nu') || aName.includes('woman') || aName.includes('mai');
            const bIsFemale = bName.includes('female') || bName.includes('nữ') || bName.includes('nu') || bName.includes('woman') || bName.includes('mai');
            if (aIsFemale && !bIsFemale) return -1;
            if (!aIsFemale && bIsFemale) return 1;
            
            return 0;
        });
        
        // Log để debug
        if (vietnameseVoices.length > 0) {
            console.log('✅ Tìm thấy ' + vietnameseVoices.length + ' giọng tiếng Việt:');
            vietnameseVoices.forEach((v, index) => {
                console.log(`  ${index + 1}. ${v.name} (${v.lang})`);
            });
        } else {
            console.warn('⚠️ Không tìm thấy giọng tiếng Việt trong danh sách ' + voices.length + ' giọng có sẵn.');
            console.log('Danh sách tất cả giọng có sẵn:');
            voices.forEach((v, index) => {
                console.log(`  ${index + 1}. ${v.name} (${v.lang})`);
            });
        }
    }

    // Load voices khi sẵn sàng - với nhiều cách để đảm bảo load được
    if (synth) {
        // Thử load ngay
        loadVietnameseVoices();
        
        // Một số trình duyệt load voices bất đồng bộ
        if (synth.onvoiceschanged !== undefined) {
            synth.onvoiceschanged = function() {
                loadVietnameseVoices();
            };
        }
        
        // Thử lại sau 500ms để đảm bảo voices đã load
        setTimeout(() => {
            loadVietnameseVoices();
        }, 500);
        
        // Thử lại sau 1s
        setTimeout(() => {
            loadVietnameseVoices();
        }, 1000);
    }

    // Làm sạch text trước khi đọc để cải thiện chất lượng phát âm
    function cleanTextForSpeech(text) {
        // Loại bỏ các ký tự markdown và HTML
        let cleaned = text
            .replace(/\*\*(.*?)\*\*/g, '$1') // **bold**
            .replace(/\*(.*?)\*/g, '$1') // *italic*
            .replace(/_(.*?)_/g, '$1') // _underline_
            .replace(/`(.*?)`/g, '$1') // `code`
            .replace(/\[(.*?)\]\(.*?\)/g, '$1') // [link](url)
            .replace(/<[^>]+>/g, '') // HTML tags
            .replace(/&nbsp;/g, ' ')
            .replace(/&amp;/g, '&')
            .replace(/&lt;/g, '<')
            .replace(/&gt;/g, '>')
            .replace(/&quot;/g, '"')
            .replace(/&#039;/g, "'");
        
        // Thay thế các ký tự đặc biệt bằng từ tương ứng
        cleaned = cleaned
            .replace(/\*/g, '')
            .replace(/-/g, ' ')
            .replace(/\n/g, '. ')
            .replace(/\s+/g, ' ')
            .trim();
        
        return cleaned;
    }

    // Xử lý queue để đọc tuần tự
    function processSpeechQueue() {
        if (isSpeaking || speechQueue.length === 0) {
            return;
        }

        const text = speechQueue.shift();
        isSpeaking = true;

        // Làm sạch text trước khi đọc
        const cleanedText = cleanTextForSpeech(text);
        
        if (!cleanedText || cleanedText.length === 0) {
            isSpeaking = false;
            processSpeechQueue(); // Xử lý tiếp theo trong queue
            return;
        }

        // Load lại voices để đảm bảo có danh sách mới nhất
        loadVietnameseVoices();

        const utterance = new SpeechSynthesisUtterance(cleanedText);
        
        // Luôn set lang là tiếng Việt
        utterance.lang = 'vi-VN';
        
        // Chọn giọng tiếng Việt tốt nhất
        if (vietnameseVoices.length > 0) {
            // Ưu tiên giọng Microsoft Mai (nữ) hoặc Microsoft Nam (nam) - giọng tiếng Việt chuẩn nhất
            let selectedVoice = vietnameseVoices.find(voice => {
                const name = voice.name.toLowerCase();
                return name.includes('microsoft mai') || 
                       name.includes('microsoft nam') ||
                       name === 'microsoft mai' ||
                       name === 'microsoft nam';
            });
            
            // Nếu không tìm thấy Microsoft Mai/Nam, dùng giọng đầu tiên trong danh sách
            if (!selectedVoice) {
                selectedVoice = vietnameseVoices[0];
            }
            
            utterance.voice = selectedVoice;
            utterance.voiceURI = selectedVoice.voiceURI;
            utterance.lang = selectedVoice.lang || 'vi-VN';
            
            console.log('✅ Sử dụng giọng tiếng Việt:', selectedVoice.name, '(' + selectedVoice.lang + ')');
            console.log('   Voice URI:', selectedVoice.voiceURI);
        } else {
            // Nếu không có giọng tiếng Việt, vẫn set lang để trình duyệt cố gắng đọc
            utterance.lang = 'vi-VN';
            console.warn('⚠️ KHÔNG TÌM THẤY GIỌNG TIẾNG VIỆT!');
            console.warn('💡 Bạn cần cài đặt giọng tiếng Việt trên Windows:');
            console.warn('   1. Mở Settings > Time & Language > Language');
            console.warn('   2. Chọn "Tiếng Việt" > Options');
            console.warn('   3. Trong phần "Speech", click "Download" để tải giọng Microsoft Mai hoặc Microsoft Nam');
            console.warn('   4. Sau khi cài xong, làm mới trang web và thử lại');
        }
        
        // Điều chỉnh thông số để đọc chuẩn tiếng Việt
        utterance.rate = 0.95; // Tốc độ vừa phải
        utterance.pitch = 1.0; // Pitch bình thường
        utterance.volume = 1.0;

        utterance.onstart = function() {
            console.log('Bắt đầu đọc:', cleanedText.substring(0, 50) + '...');
        };

        utterance.onend = function() {
            console.log('Kết thúc đọc');
            isSpeaking = false;
            // Xử lý tiếp theo trong queue
            setTimeout(() => {
                processSpeechQueue();
            }, 100);
        };

        utterance.onerror = function(event) {
            console.error('Lỗi phát âm:', event.error);
            isSpeaking = false;
            // Xử lý tiếp theo trong queue ngay cả khi có lỗi
            setTimeout(() => {
                processSpeechQueue();
            }, 100);
        };

        try {
            synth.speak(utterance);
        } catch (error) {
            console.error('Không thể phát âm:', error);
            isSpeaking = false;
            processSpeechQueue();
        }
    }

    // Text-to-Speech function với giọng tiếng Việt chuẩn
    function speakText(text) {
        if (!synth) {
            console.warn('Speech synthesis không khả dụng');
            return;
        }

        // Thêm vào queue thay vì đọc trực tiếp
        speechQueue.push(text);
        
        // Bắt đầu xử lý queue nếu chưa đang đọc
        if (!isSpeaking) {
            processSpeechQueue();
        }
    }

    // Stop speaking when chatbot is closed
    $chatbotCloseBtn.on('click', function() {
        if (synth) {
            synth.cancel();
            isSpeaking = false;
            speechQueue = []; // Xóa queue khi đóng
        }
        if (isRecording) {
            stopRecording();
        }
    });

    function toggleChatbot() {
        isOpen = !isOpen;
        if (isOpen) {
            openChatbot();
        } else {
            closeChatbot();
        }
    }

    function openChatbot() {
        $chatbotWindow.addClass('show');
        $chatbotToggleBtn.hide();
        isOpen = true;
        // Focus vào input
        setTimeout(() => {
            $chatbotInput.focus();
        }, 300);
    }

    function closeChatbot() {
        $chatbotWindow.removeClass('show');
        $chatbotToggleBtn.show();
        isOpen = false;
        // Dừng đọc và xóa queue khi đóng chatbot
        if (synth) {
            synth.cancel();
            isSpeaking = false;
            speechQueue = [];
        }
    }

    function sendMessage(fromVoice = false) {
        const message = $chatbotInput.val().trim();
        
        if (!message || isLoading) {
            return;
        }

        // Disable input và button
        isLoading = true;
        $chatbotInput.prop('disabled', true);
        $chatbotSendBtn.prop('disabled', true);
        $chatbotVoiceBtn.prop('disabled', true);

        // Hiển thị message của user
        addMessage(message, 'user');
        $chatbotInput.val('');

        // Hiển thị loading indicator
        showLoading();

        // Gửi request đến server
        $.ajax({
            url: '/Chatbot/SendMessage',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ message: message }),
            success: function(response) {
                hideLoading();
                
                if (response.success) {
                    addMessage(response.message, 'bot');
                    // Chỉ phát âm nếu message được gửi bằng voice
                    if (fromVoice) {
                        speakText(response.message);
                    }
                } else {
                    const errorMsg = 'Xin lỗi, đã xảy ra lỗi: ' + (response.message || 'Vui lòng thử lại sau.');
                    addMessage(errorMsg, 'bot');
                    // Chỉ phát âm lỗi nếu message được gửi bằng voice
                    if (fromVoice) {
                        speakText(errorMsg);
                    }
                }
            },
            error: function(xhr, status, error) {
                hideLoading();
                const errorMsg = 'Xin lỗi, không thể kết nối đến server. Vui lòng thử lại sau.';
                addMessage(errorMsg, 'bot');
                // Chỉ phát âm lỗi nếu message được gửi bằng voice
                if (fromVoice) {
                    speakText(errorMsg);
                }
                console.error('Chatbot error:', error);
            },
            complete: function() {
                // Enable input và button
                isLoading = false;
                $chatbotInput.prop('disabled', false);
                $chatbotSendBtn.prop('disabled', false);
                $chatbotVoiceBtn.prop('disabled', false);
                $chatbotInput.focus();
            }
        });
    }

    function addMessage(text, type) {
        const messageClass = type === 'user' ? 'chatbot-message-user' : 'chatbot-message-bot';
        const messageHtml = `
            <div class="chatbot-message ${messageClass}">
                <div class="message-content">${escapeHtml(text)}</div>
            </div>
        `;
        
        $chatbotMessages.append(messageHtml);
        scrollToBottom();
    }

    function showLoading() {
        const loadingHtml = `
            <div class="chatbot-message chatbot-message-loading">
                <div class="message-content">
                    <div class="loading-dot"></div>
                    <div class="loading-dot"></div>
                    <div class="loading-dot"></div>
                </div>
            </div>
        `;
        $chatbotMessages.append(loadingHtml);
        scrollToBottom();
    }

    function hideLoading() {
        $chatbotMessages.find('.chatbot-message-loading').last().remove();
    }

    function clearChat() {
        $.ajax({
            url: '/Chatbot/ClearChat',
            type: 'POST',
            success: function(response) {
                if (response.success) {
                    // Xóa tất cả messages trừ 1 message chào mừng ban đầu
                    $chatbotMessages.children().slice(1).remove();
                } else {
                    alert('Không thể xóa lịch sử: ' + (response.message || 'Đã xảy ra lỗi'));
                }
            },
            error: function() {
                alert('Không thể kết nối đến server. Vui lòng thử lại sau.');
            }
        });
    }

    function scrollToBottom() {
        $chatbotMessages.scrollTop($chatbotMessages[0].scrollHeight);
    }

    function escapeHtml(text) {
        const map = {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#039;'
        };
        return text.replace(/[&<>"']/g, function(m) { return map[m]; });
    }

    // Auto-scroll khi window mở
    $chatbotWindow.on('transitionend', function() {
        if ($chatbotWindow.hasClass('show')) {
            scrollToBottom();
        }
    });
});

