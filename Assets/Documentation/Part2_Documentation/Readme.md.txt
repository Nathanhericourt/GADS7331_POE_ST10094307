Readme.md
Local LLM Puzzle Hint System
Project Overview
This prototype demonstrates the integration of a locally hosted large language model inside Unity using Ollama.
This prototype focuses mainly on AI-assisted gameplay through a dynamic hint system.
Players must solve a small puzzle by pushing cubes onto pressure plates in order to open a locked door.
If the player becomes stuck, they can enter a designated trigger zone which activates the local AI model and generates a contextual hint.

Main Features
Local LLM integration using Ollama
AI-generated gameplay hints
Pressure plate puzzle system
Dynamic dialogue UI
Trigger-based AI interaction
Fully offline inference

Technologies Used
Unity 6
C#
Ollama
Phi3:mini
TextMeshPro

Controls
Action	Input
Move	WASD
How To Run
1.Install Ollama.
2.Download phi3:mini
3.Run:Ollama run phi3:mini in CMD
4.Open the Unity project.
5.Press Play.

AI Integration
Unity communicates with Ollama using HTTP POST requests through the local API endpoint.
The model processes prompts locally and then returns the generated responses which are displayed through the games UI.
Known Limitations
Local inference can be slow,
Generated text may occasionally repeat,
Weaker hardware may increase latency.

Credits
Developed as part of Game Design7331.
AI tools used during development:
ChatGPT
Ollama
Phi3:mini
