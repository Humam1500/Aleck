// ============================================
// IMAGE LOADING HANDLER
// ============================================
// Handles image loading with fallback and error management

document.addEventListener('DOMContentLoaded', function() {
    initializeImageHandling();
});

function initializeImageHandling() {
    // Get all product images
    const images = document.querySelectorAll('img[src]');

    images.forEach(img => {
        // Add loading attribute for better performance
        if (!img.hasAttribute('loading')) {
            img.setAttribute('loading', 'lazy');
        }

        // Handle image load error
        img.onerror = function() {
            console.warn('Failed to load image:', this.src);
            // Set fallback image
            setFallbackImage(this);
        };

        // Handle image load success
        img.onload = function() {
            // Remove loading skeleton/placeholder if exists
            this.style.background = 'none';
            this.style.opacity = '1';
        };

        // Add timeout for image loading
        setTimeout(() => {
            if (!img.complete && img.naturalHeight === 0) {
                console.warn('Image timeout:', img.src);
                setFallbackImage(img);
            }
        }, 5000);
    });
}

// Set fallback image when original fails to load
function setFallbackImage(imgElement) {
    // Use a data URL placeholder or alternate service
    // Option 1: Use a simple SVG placeholder
    const svgPlaceholder = 'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg" width="300" height="300"%3E%3Crect fill="%23f0f0f0" width="300" height="300"/%3E%3Ctext x="50%25" y="50%25" font-size="18" fill="%23999" text-anchor="middle" dominant-baseline="middle"%3EImage Not Found%3C/text%3E%3C/svg%3E';

    // Option 2: Use alternative image service (uncomment to use)
    // const fallbackUrl = 'https://via.placeholder.com/300?text=' + encodeURIComponent(imgElement.alt || 'Product Image');

    imgElement.src = svgPlaceholder;
    imgElement.style.objectFit = 'contain';
    imgElement.style.backgroundColor = '#f0f0f0';
}

// Retry image loading with exponential backoff
function retryImageLoad(imgElement, attempt = 1) {
    const maxRetries = 3;
    const retryDelay = Math.pow(2, attempt) * 1000; // Exponential backoff: 2s, 4s, 8s

    if (attempt <= maxRetries) {
        setTimeout(() => {
            if (imgElement.naturalHeight === 0) {
                const originalSrc = imgElement.src;
                // Add timestamp to bypass cache
                imgElement.src = originalSrc + (originalSrc.includes('?') ? '&' : '?') + 't=' + Date.now();

                imgElement.onload = function() {
                    console.log('Image loaded successfully on retry:', originalSrc);
                };

                imgElement.onerror = function() {
                    retryImageLoad(imgElement, attempt + 1);
                };
            }
        }, retryDelay);
    } else {
        setFallbackImage(imgElement);
    }
}

// Preload critical images
function preloadImages(imageUrls) {
    imageUrls.forEach(url => {
        const link = document.createElement('link');
        link.rel = 'preload';
        link.as = 'image';
        link.href = url;
        document.head.appendChild(link);
    });
}

// Add CSS for image loading animation
const style = document.createElement('style');
style.textContent = `
    @keyframes imagePulse {
        0% { opacity: 1; }
        50% { opacity: 0.7; }
        100% { opacity: 1; }
    }

    img[loading="lazy"]:not([src=""]) {
        animation: imagePulse 1.5s ease-in-out infinite;
    }

    img.loaded {
        animation: none !important;
        opacity: 1 !important;
    }
`;
document.head.appendChild(style);
