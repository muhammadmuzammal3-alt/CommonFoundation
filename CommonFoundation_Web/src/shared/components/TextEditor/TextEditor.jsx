import React, { memo, useState, useEffect } from "react";
import { Editor } from "react-draft-wysiwyg";
import { EditorState, Modifier, convertToRaw, convertFromRaw } from "draft-js";

const ToolbarOptions = {
  options: ["inline", "list", "textAlign"],
  inline: {
    options: ["bold", "italic", "underline"],
  },
};

const TextEditor = memo(({ onChange, contentState, maxChar, disabled }) => {
  const [editorState, setEditorState] = useState(EditorState.createEmpty());

  const onEditorStateChange = (items) => {
    setEditorState(items);
  };

  useEffect(() => {
    if (onChange) {
      onChange(convertToRaw(editorState.getCurrentContent()));
    }
    // eslint-disable-next-line
  }, [editorState]);

  useEffect(() => {
    if (contentState && contentState.blocks) {
      let data = convertFromRaw(contentState);
      if (!(data.getPlainText().length > maxChar)) {
        setEditorState(
          EditorState.push(editorState, data, "insert-characters")
        );
      } else {
        setEditorState(EditorState.createEmpty());
      }
    } else if (contentState !== null) {
      const currentContentLength = editorState
        .getCurrentContent()
        .getPlainText().length;
      const selectedTextLength = getLengthOfSelectedText();
      if (
        !(
          currentContentLength + contentState.length - selectedTextLength >
          maxChar
        )
      ) {
        let updatedContentState = Modifier.replaceText(
          editorState.getCurrentContent(),
          editorState.getSelection(),
          `${contentState}`,
          editorState.getCurrentInlineStyle()
        );
        setEditorState(
          EditorState.push(
            editorState,
            updatedContentState,
            "insert-characters"
          )
        );
      }
    }
    // eslint-disable-next-line
  }, [contentState]);

  // ------------ validate limit of characters to be input ---------------
  const currentCount = editorState.getCurrentContent().getPlainText().length;

  const getLengthOfSelectedText = () => {
    const currentSelection = editorState.getSelection();
    const isCollapsed = currentSelection.isCollapsed();

    let length = 0;

    if (!isCollapsed) {
      const currentContent = editorState.getCurrentContent();
      const startKey = currentSelection.getStartKey();
      const endKey = currentSelection.getEndKey();
      const startBlock = currentContent.getBlockForKey(startKey);
      const isStartAndEndBlockAreTheSame = startKey === endKey;
      const startBlockTextLength = startBlock.getLength();
      const startSelectedTextLength =
        startBlockTextLength - currentSelection.getStartOffset();
      const endSelectedTextLength = currentSelection.getEndOffset();
      const keyAfterEnd = currentContent.getKeyAfter(endKey);
      if (isStartAndEndBlockAreTheSame) {
        length +=
          currentSelection.getEndOffset() - currentSelection.getStartOffset();
      } else {
        let currentKey = startKey;

        while (currentKey && currentKey !== keyAfterEnd) {
          if (currentKey === startKey) {
            length += startSelectedTextLength + 1;
          } else if (currentKey === endKey) {
            length += endSelectedTextLength;
          } else {
            length += currentContent.getBlockForKey(currentKey).getLength() + 1;
          }

          currentKey = currentContent.getKeyAfter(currentKey);
        }
      }
    }
    return length;
  };

  const removeSelection = () => {
    const selection = editorState.getSelection();
    const startKey = selection.getStartKey();
    const startOffset = selection.getStartOffset();
    const endKey = selection.getEndKey();
    const endOffset = selection.getEndOffset();
    if (startKey !== endKey || startOffset !== endOffset) {
      const updatedContent = Modifier.removeRange(
        editorState.getCurrentContent(),
        selection,
        "forward"
      );
      const tempEditorState = EditorState.push(
        editorState,
        updatedContent,
        "remove-range"
      );
      setEditorState(tempEditorState);
      return tempEditorState;
    }
    return editorState;
  };

  const addPastedContent = (input, editorState) => {
    const inputLength = editorState.getCurrentContent().getPlainText().length;
    let remLength = maxChar - inputLength;
    const updatedContent = Modifier.insertText(
      editorState.getCurrentContent(),
      editorState.getSelection(),
      input.slice(0, remLength)
    );
    setEditorState(
      EditorState.push(editorState, updatedContent, "insert-characters")
    );
  };

  const handleBeforeInput = () => {
    const currentContentLength = editorState
      .getCurrentContent()
      .getPlainText().length;
    const selectedTextLength = getLengthOfSelectedText();
    if (currentContentLength - selectedTextLength > maxChar - 1) {
      return "handled";
    }
    return "not-handled";
  };

  const handlePastedText = (pastedText) => {
    const currentContentLength = editorState
      .getCurrentContent()
      .getPlainText().length;
    const selectedTextLength = getLengthOfSelectedText();
    if (
      currentContentLength + pastedText.length - selectedTextLength >
      maxChar
    ) {
      const selection = editorState.getSelection();
      const isCollapsed = selection.isCollapsed();
      const tempEditorState = !isCollapsed ? removeSelection() : editorState;
      addPastedContent(pastedText, tempEditorState);
      return "handled";
    }
    return "not-handled";
  };

  return (
    <div className="text-editor">
      <Editor
        editorState={editorState}
        wrapperClassName="demo-wrapper"
        editorClassName="demo-editor"
        onEditorStateChange={onEditorStateChange}
        handleBeforeInput={handleBeforeInput}
        handlePastedText={handlePastedText}
        toolbar={ToolbarOptions}
        readOnly={disabled}
        stripPastedStyles={true}
      />
      {maxChar ? (
        <div className="text-right">
          {`Max ${currentCount}/${maxChar} char.`}
        </div>
      ) : (
        ""
      )}
    </div>
  );
});

export default TextEditor;
