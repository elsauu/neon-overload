extends Area2D

@export var speed = 250

func _process(delta):

	position.x -= speed * delta

	if position.x < -100:
		queue_free()
