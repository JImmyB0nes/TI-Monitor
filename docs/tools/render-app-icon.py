"""Zeichnet das TI-Monitor-Icon (Konnektor-Geraet mit Status-LED und Funkwellen)."""
import sys
from PIL import Image, ImageDraw, ImageFilter

# Aufruf: python docs/tools/render-app-icon.py <Zielordner>
# Erzeugt app-icon.png (256), app-icon-128.png, TIMonitor.ico (16–256) und preview.png.
OUT = sys.argv[1]
S = 1024  # Arbeitsgroesse, wird herunterskaliert (Supersampling)

def lerp(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))

def background(size):
    top, bottom = (20, 184, 166), (30, 58, 138)   # teal-500 -> blue-900
    grad = Image.new("RGBA", (size, size))
    px = grad.load()
    for y in range(size):
        for x in range(size):
            t = (x * 0.35 + y * 0.65) / size
            px[x, y] = lerp(top, bottom, min(1, t)) + (255,)
    mask = Image.new("L", (size, size), 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, size - 1, size - 1], radius=int(size * 0.22), fill=255)
    tile = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    tile.paste(grad, (0, 0), mask)
    # dezenter Glanz oben
    gloss = Image.new("L", (size, size), 0)
    ImageDraw.Draw(gloss).ellipse([-size * 0.3, -size * 0.75, size * 1.3, size * 0.45], fill=38)
    gloss = Image.composite(gloss, Image.new("L", (size, size), 0), mask)
    tile = Image.alpha_composite(tile, Image.merge("RGBA", [Image.new("L", (size, size), 255)] * 3 + [gloss]))
    return tile

def draw_icon(simple):
    img = background(S)
    d = ImageDraw.Draw(img)
    white = (255, 255, 255, 255)

    # Funkwellen oben rechts (MQTT / Home Assistant)
    cx, cy = int(S * 0.50), int(S * 0.45)
    widths = [int(S * 0.055)] * 3
    radii = [0.12, 0.215, 0.31] if not simple else [0.14, 0.27]
    for r in radii:
        rr = int(S * r)
        d.arc([cx - rr, cy - rr, cx + rr, cy + rr], start=-138, end=-42, fill=white, width=int(S * (0.055 if not simple else 0.075)))
    dot = int(S * (0.04 if not simple else 0.055))
    d.ellipse([cx - dot, cy - dot - S * 0.01, cx + dot, cy + dot - S * 0.01], fill=white)

    # Konnektor-Gehaeuse
    x0, y0, x1, y1 = int(S * 0.15), int(S * 0.55), int(S * 0.85), int(S * 0.84)
    shadow = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    ImageDraw.Draw(shadow).rounded_rectangle([x0, y0 + S * 0.025, x1, y1 + S * 0.025], radius=int(S * 0.07), fill=(10, 20, 50, 110))
    img = Image.alpha_composite(img, shadow.filter(ImageFilter.GaussianBlur(S * 0.02)))
    d = ImageDraw.Draw(img)
    d.rounded_rectangle([x0, y0, x1, y1], radius=int(S * 0.07), fill=white)

    navy = (30, 58, 138, 255)
    my = (y0 + y1) // 2
    if not simple:
        # Netzwerkbuchsen
        pw, ph, gap = int(S * 0.085), int(S * 0.085), int(S * 0.035)
        px0 = x0 + int(S * 0.07)
        for i in range(3):
            l = px0 + i * (pw + gap)
            d.rounded_rectangle([l, my - ph // 2, l + pw, my + ph // 2], radius=int(S * 0.015), fill=navy)
            # Kerbe der RJ45-Buchse
            d.rectangle([l + pw * 0.3, my + ph // 2 - ph * 0.28, l + pw * 0.7, my + ph // 2], fill=white)
    else:
        bw = int(S * 0.36)
        l = x0 + int(S * 0.08)
        d.rounded_rectangle([l, my - int(S * 0.045), l + bw, my + int(S * 0.045)], radius=int(S * 0.03), fill=navy)

    # Status-LED (gruen) mit Halo
    lr = int(S * (0.05 if not simple else 0.065))
    lx, ly = x1 - int(S * 0.12), my
    halo = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    ImageDraw.Draw(halo).ellipse([lx - lr * 2, ly - lr * 2, lx + lr * 2, ly + lr * 2], fill=(34, 197, 94, 120))
    img = Image.alpha_composite(img, halo.filter(ImageFilter.GaussianBlur(lr * 0.6)))
    d = ImageDraw.Draw(img)
    d.ellipse([lx - lr, ly - lr, lx + lr, ly + lr], fill=(22, 163, 74, 255))
    return img

full = draw_icon(simple=False)
small = draw_icon(simple=True)

def down(img, n):
    return img.resize((n, n), Image.LANCZOS)

full.resize((256, 256), Image.LANCZOS).save(f"{OUT}/app-icon.png")
full.resize((128, 128), Image.LANCZOS).save(f"{OUT}/app-icon-128.png")
sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256]
frames = [down(small if n <= 24 else full, n) for n in sizes]
frames[-1].save(f"{OUT}/TIMonitor.ico", format="ICO", sizes=[(n, n) for n in sizes], append_images=frames[:-1])
# Vorschau-Blatt
sheet = Image.new("RGBA", (sum(sizes) + 20 * len(sizes) + 20, 300), (243, 246, 251, 255))
x = 20
for f in frames:
    sheet.paste(f, (x, 280 - f.size[1]), f)
    x += f.size[0] + 20
sheet.save(f"{OUT}/preview.png")
