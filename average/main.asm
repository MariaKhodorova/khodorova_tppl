section .data
    x       dd  5, 3, 2, 6, 1, 7, 4
    y       dd  0, 10, 1, 9, 2, 8, 5
    len     equ 7
    buffer  times 12 db 0
    newline db 10

section .text
    global _start

_start:
    mov esi, 0
    mov ebx, 0

.loop:
    mov eax, [x + esi * 4]
    sub eax, [y + esi * 4]
    add ebx, eax
    inc esi
    cmp esi, len
    jl .loop

    mov eax, ebx
    cdq
    mov ecx, len
    idiv ecx

    call int_to_string
    call print_result

    mov eax, 1
    xor ebx, ebx
    int 0x80

int_to_string:
    mov edi, buffer + 11
    mov byte [edi], 0
    mov ecx, 10
    test eax, eax
    jns .convert
    neg eax
    mov byte [buffer], '-'
.convert:
    dec edi
    xor edx, edx
    div ecx
    add dl, '0'
    mov [edi], dl
    test eax, eax
    jnz .convert
    cmp byte [buffer], '-'
    jne .done
    dec edi
    mov byte [edi], '-'
.done:
    ret

print_result:
    mov ecx, edi
    mov edx, buffer + 12
    sub edx, ecx
    mov eax, 4
    mov ebx, 1
    int 0x80
    mov eax, 4
    mov ebx, 1
    mov ecx, newline
    mov edx, 1
    int 0x80
    ret