extends Node2D

@export var obstacle_scene: PackedScene

var spawn_time = 2.0

func _ready():
	spawn_loop()

func spawn_loop():
	while true:
		await get_tree().create_timer(spawn_time).timeout
		spawn_obstacle()

func spawn_obstacle():
	var obstacle = obstacle_scene.instantiate()
	obstacle.position = Vector2(900, randf_range(100,500))
	add_child(obstacle)
