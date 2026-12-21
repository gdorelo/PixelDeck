"""Optional Local Whisper adapter. Transcripts stay local and out of Rainmeter."""
import os
import time
from pathlib import Path
import win32event
import win32clipboard
from datetime import datetime


class DeckBridge:
    def __init__(self):
        self.path = Path(os.environ["LOCALAPPDATA"]) / "PixelDeck" / "Whisper.status"
        self.actions = ("dictate", "call", "stop", "file", "copy", "reveal")
        self.handles = [win32event.CreateEvent(None, False, False, "Local\\PixelDeck.Whisper." + name)
                        for name in self.actions]
        self.last = None
        self.next = 0
        self.folder = Path.home() / "Whisper Transcripts" / "Dictations"
        self.latest = None
        self.pending = ""
        self.message = ""
        self.until = 0
        try:
            self.latest = max((p for p in self.folder.glob("????????-??????-??????.txt")
                               if p.stem.replace("-", "").isdigit() and p.is_file()), default=None)
        except OSError:
            pass

    def report(self, message, seconds=0):
        self.message = message
        self.until = time.monotonic() + seconds if seconds else 0
        self.next = 0

    def save_dictation(self, text):
        self.latest = None
        self.pending = text.strip()
        if not self.pending:
            self.report("empty")
            return
        try:
            self.folder.mkdir(parents=True, exist_ok=True)
            dest = self.folder / (datetime.now().strftime("%Y%m%d-%H%M%S-%f") + ".txt")
            tmp = dest.with_suffix(".part")
            with tmp.open("x", encoding="utf-8") as f:
                f.write(self.pending)
            tmp.rename(dest)
            self.latest = dest
            self.pending = ""
            self.report("saved")
        except OSError:
            self.report("unsaved")

    def result_action(self, action):
        if action == "reveal":
            if self.latest:
                import subprocess
                try:
                    subprocess.Popen(["explorer.exe", "/select,", str(self.latest)])
                except OSError:
                    self.report("missing", 3)
            return
        if not self.latest and not self.pending:
            return
        try:
            text = self.pending or self.latest.read_text(encoding="utf-8")
        except (OSError, UnicodeError):
            self.report("missing", 3)
            return
        try:
            win32clipboard.OpenClipboard()
            try:
                win32clipboard.EmptyClipboard()
                win32clipboard.SetClipboardText(text, win32clipboard.CF_UNICODETEXT)
            finally:
                win32clipboard.CloseClipboard()
            self.report("copied", 2)
        except win32clipboard.error:
            self.report("retry", 3)

    def poll(self, mode, target, toggle, record, choose):
        index = win32event.WaitForMultipleObjects(self.handles, False, 0)
        if index >= len(self.actions):
            return
        action = self.actions[index]
        if action == "stop":
            if mode == "Dictating":
                toggle(target)
            elif mode == "Recording call":
                record()
        elif mode == "Ready":
            if action in ("copy", "reveal"):
                self.result_action(action)
            elif action == "dictate":
                # A zero destination requests save-only capture in the companion.
                toggle(0)
            elif action == "call":
                record()
            elif action == "file":
                choose()

    def publish(self, mode, elapsed=0, levels=()):
        now = time.monotonic()
        if self.until and now >= self.until:
            self.report("")
        if mode == self.last and now < self.next:
            return
        self.last = mode
        self.next = now + (0.19 if levels else 3)
        mic, playback = (list(levels) + [0, 0])[:2]
        try:
            self.path.parent.mkdir(exist_ok=True)
            tmp = self.path.with_suffix(".tmp")
            result = self.message or ("saved" if self.latest else "unsaved" if self.pending else "")
            stamp = self.latest.stem if self.latest else ""
            packet = f"{int(time.time())}|{mode}|{elapsed}|{int(mic)}|{int(playback)}"
            tmp.write_text(f"{packet}|{result}|{stamp}", encoding="ascii")
            tmp.replace(self.path)
        except OSError:
            self.next = now + 1
