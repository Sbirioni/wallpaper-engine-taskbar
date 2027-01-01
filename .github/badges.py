"""Draws stars.svg and downloads.svg in the style of docs/badges: python badges.py <stars> <downloads> <folder>"""
import sys

COLORS = "1fb5b0 2f7df0 7a4df0 d94bd0 ff5f86 ff9a62 ff5f86 d94bd0 7a4df0 2f7df0 1fb5b0".split()
STOPS = "".join(f'<stop offset="{i / 10:.3f}" stop-color="#{c}"/>' for i, c in enumerate(COLORS))


def badge(label, label_width, number, shift):
    edge = 12 + label_width + 11  # where the dark part ends
    number_width = 7.55 * len(number)
    width = round(edge + 10.5 + number_width + 11.3)
    return width, f'''<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="30" viewBox="0 0 {width} 30" role="img" aria-label="{label}: {number}"><title>{label}: {number}</title><defs><linearGradient id="g" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="900" y2="0" spreadMethod="repeat">{STOPS}</linearGradient></defs><style>.w{{animation:m 9s linear infinite}}@keyframes m{{from{{transform:translateX(-{shift + 900}px)}}to{{transform:translateX(-{shift}px)}}}}@media(prefers-reduced-motion:reduce){{.w{{animation:none;transform:translateX(-{shift}px)}}}}</style><clipPath id="c"><rect width="{width}" height="30" rx="8"/></clipPath><g clip-path="url(#c)"><rect class="w" width="{shift + 1800 + width}" height="30" fill="url(#g)"/><path fill="#10141c" d="M1.5 9a7.5 7.5 0 0 1 7.5-7.5H{edge:.1f}v27H9A7.5 7.5 0 0 1 1.5 21z"/></g><g font-family="Segoe UI,Inter,Helvetica,Arial,sans-serif" font-size="13" fill="#fff"><text x="12" y="19.6" font-weight="600" textLength="{label_width}">{label}</text><text x="{edge + 10.5:.1f}" y="19.6" font-weight="700" textLength="{number_width:.1f}">{number}</text></g></svg>
'''


stars, downloads = str(int(sys.argv[1])), str(int(sys.argv[2]))
width, svg = badge("Stars", 29.0, stars, 894)  # the colours go on from the Discord badge
open(sys.argv[3] + "/stars.svg", "w").write(svg)
open(sys.argv[3] + "/downloads.svg", "w").write(badge("Downloads", 65.9, downloads, 894 + width + 5)[1])
