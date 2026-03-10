extends Node2D

var score = 0

@onready var label = $CanvasLayer/ScoreLabel
@onready var lives_label = $CanvasLayer/LivesLabel
@onready var player = $Player

func _process(delta):

	score += delta * 10

	label.text = "Score: " + str(int(score))
	lives_label.text = "Lives: " + str(player.lives)
