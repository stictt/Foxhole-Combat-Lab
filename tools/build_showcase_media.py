from __future__ import annotations

from pathlib import Path

from PIL import Image, ImageDraw, ImageFont


ROOT = Path(__file__).resolve().parents[1]
OUTPUT = ROOT / "docs" / "assets" / "showcase"

SCREENSHOTS = (
    ("mass-comparison.png", "MASS COMPARISON", "280,000 simulated battles across four armour scenarios"),
    ("duel-statistics.png", "1 × 1 DUEL", "Win rates, battle duration, shots, and penetrations"),
    ("penetration-lab.png", "PENETRATION LAB", "Live angle, armour, damage, and time-to-kill analysis"),
)

CANVAS_SIZE = (1000, 680)
HEADER_HEIGHT = 72
OUTER_MARGIN = 16
GOLD = (210, 174, 87)
TEXT = (237, 241, 238)
MUTED = (155, 174, 166)
BACKGROUND = (10, 15, 13)
CARD = (20, 27, 24)
BORDER = (48, 62, 56)


def font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont:
    filename = "seguisb.ttf" if bold else "segoeui.ttf"
    return ImageFont.truetype(str(Path("C:/Windows/Fonts") / filename), size)


def crop_system_overlay(image: Image.Image, filename: str) -> Image.Image:
    # The two main-window captures include the Windows activation overlay only
    # in the bottom status strip. The Wiki laboratory is a bounded child window.
    if filename in {"mass-comparison.png", "duel-statistics.png"} and image.height == 893:
        return image.crop((0, 0, image.width, image.height - 36))
    return image


def normalise_screenshots() -> list[tuple[Image.Image, str, str]]:
    normalised: list[tuple[Image.Image, str, str]] = []

    for filename, title, subtitle in SCREENSHOTS:
        path = OUTPUT / filename
        image = Image.open(path).convert("RGB")
        image = crop_system_overlay(image, filename)
        image.save(path, optimize=True)
        normalised.append((image, title, subtitle))

    return normalised


def rounded_screenshot(image: Image.Image, size: tuple[int, int]) -> Image.Image:
    resized = image.copy()
    resized.thumbnail(size, Image.Resampling.LANCZOS)

    frame = Image.new("RGB", size, CARD)
    x = (size[0] - resized.width) // 2
    y = (size[1] - resized.height) // 2

    mask = Image.new("L", resized.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle(
        (0, 0, resized.width - 1, resized.height - 1),
        radius=8,
        fill=255,
    )
    frame.paste(resized, (x, y), mask)
    return frame


def compose_stage(image: Image.Image, title: str, subtitle: str) -> Image.Image:
    canvas = Image.new("RGB", CANVAS_SIZE, BACKGROUND)
    draw = ImageDraw.Draw(canvas)

    draw.text((OUTER_MARGIN + 4, 14), "FOXHOLE // COMBAT LAB", font=font(22, bold=True), fill=TEXT)
    draw.text((OUTER_MARGIN + 4, 43), title, font=font(14, bold=True), fill=GOLD)

    subtitle_font = font(13)
    subtitle_width = draw.textbbox((0, 0), subtitle, font=subtitle_font)[2]
    draw.text(
        (CANVAS_SIZE[0] - OUTER_MARGIN - subtitle_width - 4, 44),
        subtitle,
        font=subtitle_font,
        fill=MUTED,
    )

    draw.rectangle((0, HEADER_HEIGHT - 2, CANVAS_SIZE[0], HEADER_HEIGHT), fill=GOLD)

    card_box = (
        OUTER_MARGIN,
        HEADER_HEIGHT + OUTER_MARGIN,
        CANVAS_SIZE[0] - OUTER_MARGIN,
        CANVAS_SIZE[1] - OUTER_MARGIN,
    )
    draw.rounded_rectangle(card_box, radius=10, fill=CARD, outline=BORDER, width=2)

    image_area = (
        card_box[2] - card_box[0] - 12,
        card_box[3] - card_box[1] - 12,
    )
    screenshot = rounded_screenshot(image, image_area)
    canvas.paste(screenshot, (card_box[0] + 6, card_box[1] + 6))
    return canvas


def build_animation(stages: list[Image.Image]) -> tuple[list[Image.Image], list[int]]:
    frames: list[Image.Image] = []
    durations: list[int] = []

    for index, stage in enumerate(stages):
        frames.append(stage)
        durations.append(1700)

        next_stage = stages[(index + 1) % len(stages)]
        for step in range(1, 9):
            amount = step / 9
            frames.append(Image.blend(stage, next_stage, amount))
            durations.append(65)

    return frames, durations


def shared_palette(stages: list[Image.Image]) -> Image.Image:
    samples = [stage.resize((250, 170), Image.Resampling.LANCZOS) for stage in stages]
    sample_sheet = Image.new("RGB", (250, 170 * len(samples)))
    for index, sample in enumerate(samples):
        sample_sheet.paste(sample, (0, index * 170))
    return sample_sheet.quantize(colors=128, method=Image.Quantize.MEDIANCUT)


def main() -> None:
    OUTPUT.mkdir(parents=True, exist_ok=True)
    sources = normalise_screenshots()
    stages = [compose_stage(*source) for source in sources]
    frames, durations = build_animation(stages)

    palette = shared_palette(stages)
    gif_frames = [
        frame.quantize(palette=palette, dither=Image.Dither.NONE)
        for frame in frames
    ]
    gif_path = OUTPUT / "foxhole-combat-lab-demo.gif"
    gif_frames[0].save(
        gif_path,
        save_all=True,
        append_images=gif_frames[1:],
        duration=durations,
        loop=0,
        disposal=2,
        optimize=True,
    )

    print(f"Wrote {len(SCREENSHOTS)} screenshots and {len(gif_frames)} GIF frames")
    print(f"GIF: {gif_path}")


if __name__ == "__main__":
    main()
