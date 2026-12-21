"""Optional Local Whisper adapter. Only timing and levels go to the widget."""
import os
import time
from pathlib import Path
import win32event


class DeckBridge:
    def __init__(self):
        self.path = Path(os.environ["LOCALAPPDATA"]) / "PixelDeck" / "Whisper.status"
        self.actions = ("dictate", "call", "stop", "file")
        self.handles = [win32event.CreateEvent(None, False, False, "Local\\PixelDeck.Whisper." + name)
                        for name in self.actions]
        self.last = None
        self.next = 0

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
            if action == "dictate":
                toggle(target)
            elif action == "call":
                record()
            elif action == "file":
                choose()

    def publish(self, mode, elapsed=0, levels=()):
        now = time.monotonic()
        if mode == self.last and now < self.next:
            return
        self.last = mode
        self.next = now + (0.19 if levels else 3)
        mic, playback = (list(levels) + [0, 0])[:2]
        try:
            self.path.parent.mkdir(exist_ok=True)
            tmp = self.path.with_suffix(".tmp")
            tmp.write_text(f"{int(time.time())}|{mode}|{elapsed}|{int(mic)}|{int(playback)}", encoding="ascii")
            tmp.replace(self.path)
        except OSError:
            self.next = now + 1
